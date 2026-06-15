using System;
using System.IO;
using System.Linq;
using Avalonia;
using Avalonia.Controls;
using Avalonia.Markup.Xaml;
using Avalonia.Media.Imaging;
using Avalonia.Platform.Storage;
using demo_material.Models;
using MsBox.Avalonia;

namespace demo_material;

public partial class AddEditWindow : Window
{
    User localUser;
    private string ImageName;
    private string currentphoto;
    private Tovar updatetovar;

    public AddEditWindow()
    {
        InitializeComponent();
        DataContext = new Tovar();

        IdTextBox.IsVisible = false;

        LoadCat();
        LoadMan();
        LoadSup();

        DeleteBut.IsVisible = false;
        AddBut.IsVisible = true;
        EditBut.IsVisible = false;





    }


    public AddEditWindow(User user)
    {
        localUser = user;
    }



    public AddEditWindow(User user, Tovar tovar)
    {
        InitializeComponent();
        using var context = new DiplomContext();
        localUser = user;
        updatetovar = tovar;
        DataContext = updatetovar;

        ImageBox.Source = updatetovar.GetPhoto;

        IdTextBox.IsVisible = true;

        LoadCat();
        LoadMan();
        LoadSup();


        DeleteBut.IsVisible = true;
        AddBut.IsVisible = false;
        EditBut.IsVisible = true;


        Manufacturer.SelectedItem = updatetovar.Manufacturer.ManufacturerName;
        Supplier.SelectedItem = updatetovar.Supplier.SupplierName;
        Category.SelectedItem = updatetovar.Category.CategoryName;


    }

    private void LoadCat()
    {
        using var context = new DiplomContext();
        Category.ItemsSource = context.Categories.Select(x => x.CategoryName).ToList();

    }

    private void LoadMan()
    {
        using var context = new DiplomContext();
        Manufacturer.ItemsSource = context.Manufacturers.Select(x => x.ManufacturerName).ToList();

    }

    private void LoadSup()
    {
        using var context = new DiplomContext();
        Supplier.ItemsSource = context.Suppliers.Select(x => x.SupplierName).ToList();

    }


    private async void AddBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        try
        {
            using var context = new DiplomContext();
            var newTovar = DataContext as Tovar;

            if(string.IsNullOrEmpty(ArticleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }


            if (string.IsNullOrEmpty(DescriptionBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(TitleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CostBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DiscountBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(QuantityBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (Supplier.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (Manufacturer.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (Category.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (ImageBox.Source == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }


            decimal.TryParse(CostBox.Text, out decimal cost);
            int.TryParse(QuantityBox.Text, out int  quantity);
            int.TryParse(DiscountBox.Text, out int discount);

            if (cost < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (quantity < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (discount < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            newTovar!.Photo = "/images/" + ImageName;

            newTovar!.Manufacturer = context.Manufacturers.FirstOrDefault(x => x.ManufacturerName == Manufacturer.SelectedItem.ToString())!;
            newTovar!.Supplier = context.Suppliers.FirstOrDefault(x => x.SupplierName == Supplier.SelectedItem.ToString())!;
            newTovar!.Category = context.Categories.FirstOrDefault(x => x.CategoryName == Category.SelectedItem.ToString())!;

            context.Tovars.Add(newTovar);
            await context.SaveChangesAsync();

            var mess = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await mess.ShowAsync();

            if(Class1.isAdmin == true)
            {
                CatalogWindow catalogWindow = new CatalogWindow(Class1._user);
                catalogWindow.Show();
                this.Close();

            }


        }
        catch(Exception ex)
        {
            var excep = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("", excep, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();

        }

    }


    private async void EditBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
       
        try
        {
            using var context = new DiplomContext();
            var updatetovar = DataContext as Tovar;

            if (string.IsNullOrEmpty(ArticleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }


            if (string.IsNullOrEmpty(DescriptionBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(TitleBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(CostBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(DiscountBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (string.IsNullOrEmpty(QuantityBox.Text))
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (Supplier.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (Manufacturer.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (Category.SelectedItem == null)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

      


            decimal.TryParse(CostBox.Text, out decimal cost);
            int.TryParse(QuantityBox.Text, out int quantity);
            int.TryParse(DiscountBox.Text, out int discount);

            if (cost < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (quantity < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if (discount < 0)
            {
                var error = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
                await error.ShowAsync();
                return;
            }

            if(!string.IsNullOrEmpty(ImageName))
            {
                updatetovar!.Photo = "images/" + ImageName;
            }
            else if(!string.IsNullOrEmpty(currentphoto))
            {
                updatetovar!.Photo = currentphoto;
            }


            updatetovar!.Manufacturer = context.Manufacturers.FirstOrDefault(x => x.ManufacturerName == Manufacturer.SelectedItem.ToString())!;
            updatetovar!.Supplier = context.Suppliers.FirstOrDefault(x => x.SupplierName == Supplier.SelectedItem.ToString())!;
            updatetovar!.Category = context.Categories.FirstOrDefault(x => x.CategoryName == Category.SelectedItem.ToString())!;

            context.Tovars.Update(updatetovar);
            await context.SaveChangesAsync();

            var mess = MessageBoxManager.GetMessageBoxStandard("", "", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
            await mess.ShowAsync();

            if (Class1.isAdmin == true)
            {
                CatalogWindow catalogWindow = new CatalogWindow(Class1._user);
                catalogWindow.Show();
                this.Close();

            }


        }
        catch(Exception ex)
        {
            var excep = ex.ToString();
            var error = MessageBoxManager.GetMessageBoxStandard("", excep, MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Error);
            await error.ShowAsync();

        }



    }



    private async void DeleteBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        using var context = new DiplomContext();

        var tovarId = updatetovar.TovarId;
        var tovarToDelete = context.Tovars.Where(x => x.TovarId == tovarId).FirstOrDefault();

        context.Tovars.Remove(tovarToDelete!);
        await context.SaveChangesAsync();

        var mess = MessageBoxManager.GetMessageBoxStandard("Успещно", "Удален", MsBox.Avalonia.Enums.ButtonEnum.Ok, MsBox.Avalonia.Enums.Icon.Success);
        await mess.ShowAsync();

        if (Class1.isAdmin == true)
        {
            CatalogWindow catalogWindow = new CatalogWindow(Class1._user);
            catalogWindow.Show();
            this.Close();
        }





    }


    private async void AddImageBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        var toplevel = TopLevel.GetTopLevel(this);
        var file = await toplevel.StorageProvider.SaveFilePickerAsync(new Avalonia.Platform.Storage.FilePickerSaveOptions
        {
            Title = "Добавить картинку",
            FileTypeChoices = new[]
            {
                FilePickerFileTypes.All
            }

        });

        ImageBox.Source = new Bitmap(file.Path.LocalPath);
        ImageName = Guid.NewGuid().ToString() + ".png";
        var targetPath = AppDomain.CurrentDomain.BaseDirectory + "images/" + ImageName;
        File.Copy(file.Path.LocalPath, targetPath);


    }

    private async void BackBut_Click(object? sender, Avalonia.Interactivity.RoutedEventArgs e)
    {
        if(Class1.isAdmin == true)
        {
            CatalogWindow catalogWindow = new CatalogWindow(Class1._user);
            catalogWindow.Show();
            this.Close();
        }

    }


}