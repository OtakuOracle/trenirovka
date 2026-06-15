using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using demo_material.Models;
using Microsoft.EntityFrameworkCore;
using MsBox.Avalonia;

namespace demo_material;

public partial class CatalogWindow : Window
{
    User localUser;
    public CatalogWindow()
    {
        InitializeComponent();
        using var context = new DiplomContext();
        Get();
        LoadBox();
        FioTextBlock.Text = "Гость";
        Visibility(3);
    }

    public CatalogWindow(User user)
    {
        InitializeComponent();
        using var context = new DiplomContext();
        localUser = user;
        Get();
        LoadBox();
        FioTextBlock.Text = user.FullName;
        Visibility(user.RoleId);
    }

    public void Visibility(int roleId)
    {
        switch( roleId)
        {
            case 1: FilterMan.IsVisible = true; SortCost.IsVisible = true; Filter.IsVisible = true; SearchBox.IsVisible = true; AddBut.IsVisible = true; break;
            case 2: FilterMan.IsVisible = true; SortCost.IsVisible = true; Filter.IsVisible = true; SearchBox.IsVisible = true; break;

        }
    }




    public void Get()
    {
        using var context = new DiplomContext();

        var allTovars = context.Tovars
                               .Include(x => x.Supplier)
                               .Include(x => x.Manufacturer)
                               .Include(x => x.Category)
                               .ToList();


        if(Filter.SelectedIndex != -1)
        {
            switch (Filter.SelectedIndex)
            {
                case 0:
                    allTovars = allTovars;
                    break;
                case 1:
                    allTovars = allTovars.Where(x => x.Discount >= 0 && x.Discount <= 12).ToList();
                    break;
                case 2:
                    allTovars = allTovars.Where(x => x.Discount >= 12 && x.Discount <= 19).ToList();
                    break;
                case 3:
                    allTovars = allTovars.Where(x => x.Discount >= 19).ToList();
                    break;
            }
        }

        if (FilterMan.SelectedItem != null && FilterMan.SelectedIndex != 0)
        {
            allTovars = allTovars.Where(x => x.Manufacturer.ManufacturerName == FilterMan.SelectedItem.ToString()).ToList();
        }



        switch (SortCost.SelectedIndex)
        {
            case 0:
                allTovars = allTovars.OrderBy(x => x.Cost).ToList();
                break;
            case 1:
                allTovars = allTovars.OrderByDescending(x => x.Cost).ToList();
                break;
        }


        if (SearchBox.Text != null)
        {
            allTovars = allTovars.Where(x =>
            x.Article.ToLower().Contains(SearchBox.Text) ||
            x.Category.CategoryName.ToLower().Contains(SearchBox.Text) ||
            x.Supplier.SupplierName.ToLower().Contains(SearchBox.Text) ||
            x.Description.ToLower().Contains(SearchBox.Text)

            ).ToList();

        }




        TovarsBox.ItemsSource = allTovars;
    }



    private void SearchBox_KeyUp(object? sender, Avalonia.Input.KeyEventArgs e)
    {
        Get();
    }




    private void Filter_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();

    }


    private void SortCost_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();

    }


    private void FilterMan_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        Get();

    }
    private void LoadBox()
    {
        using var context = new DiplomContext();
        var man = context.Manufacturers.Select(x => x.ManufacturerName).ToList();
        man.Add("Все производители");
        FilterMan.ItemsSource = man.OrderByDescending(x => x == "Все производители");
        FilterMan.SelectedIndex = 0;

    }


    private async void TovarsBox_SelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if(TovarsBox.SelectedItem is Tovar tovar)
        {
            if(Class1.isAdmin == true)
            {
                AddEditWindow addeditwindow = new AddEditWindow(localUser, tovar);
                addeditwindow.Show();
                this.Close();
            }
            else
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
            }
        }
   
       
    }


    private async void AddBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        AddEditWindow addEditWindow = new AddEditWindow();
        addEditWindow.Show();
        this.Close();

    }


    private async void BackBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        MainWindow mainWindow = new MainWindow();
        mainWindow.Show();
        this.Close();

    }



}