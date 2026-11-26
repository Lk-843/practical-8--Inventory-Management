using Practical_08_Inventory_Management.Data;
using Practical_08_Inventory_Management.Models;
using System;
using System.Globalization;
using System.Web.UI.WebControls;

namespace Practical_08_Inventory_Management
{
    public partial class Inventory : System.Web.UI.Page
    {
        private readonly InventoryRepository repository = new InventoryRepository();

        protected void Page_Load(object sender, EventArgs e)
        {
            if (!IsPostBack)
                LoadProducts();
        }

        private void LoadProducts()
        {
            GridViewProducts.DataSource = repository.GetAllProducts();
            GridViewProducts.DataBind();
        }

        protected void btnAddProduct_Click(object sender, EventArgs e)
        {
            string productName = txtProductName.Text.Trim();
            string category = txtCategory.Text.Trim();

            decimal price;
            int quantity;

            if (productName.Length == 0 || category.Length == 0)
            {
                ShowMessage("Product name and category are required.", true);
                return;
            }

            if (!decimal.TryParse(txtPrice.Text, NumberStyles.Number,
                CultureInfo.InvariantCulture, out price) || price < 0)
            {
                ShowMessage("Enter a valid price greater than or equal to zero.", true);
                return;
            }

            if (!int.TryParse(txtQuantity.Text, out quantity) || quantity < 0)
            {
                ShowMessage("Enter a valid quantity greater than or equal to zero.", true);
                return;
            }

            Product product = new Product
            {
                ProductName = productName,
                Category = category,
                Price = price,
                Quantity = quantity
            };

            try
            {
                if (string.IsNullOrEmpty(hfProductId.Value))
                {
                    repository.AddProduct(product);
                    ShowMessage("Product added successfully.", false);
                }
                else
                {
                    product.ProductId = Convert.ToInt32(hfProductId.Value);
                    repository.UpdateProduct(product);
                    ShowMessage("Product updated successfully.", false);
                }

                LoadProducts();
                ClearForm();
            }
            catch (Exception)
            {
                ShowMessage("The operation could not be completed. Check the database connection and try again.", true);
            }
        }

        private void ClearForm()
        {
            hfProductId.Value = string.Empty;
            txtProductName.Text = string.Empty;
            txtCategory.Text = string.Empty;
            txtPrice.Text = string.Empty;
            txtQuantity.Text = string.Empty;
            btnAddProduct.Text = "Add Product";
        }

        protected void btnClear_Click(object sender, EventArgs e)
        {
            ClearForm();
            lblMessage.Text = string.Empty;
        }

        protected void GridViewProducts_SelectedIndexChanged(object sender, EventArgs e)
        {
            int productId = Convert.ToInt32(GridViewProducts.SelectedDataKey.Value);
            Product product = repository.GetAllProducts().Find(p => p.ProductId == productId);

            if (product == null)
            {
                ShowMessage("The selected product was not found.", true);
                return;
            }

            hfProductId.Value = product.ProductId.ToString();
            txtProductName.Text = product.ProductName;
            txtCategory.Text = product.Category;
            txtPrice.Text = product.Price.ToString(CultureInfo.InvariantCulture);
            txtQuantity.Text = product.Quantity.ToString();
            btnAddProduct.Text = "Update Product";
            ShowMessage("Edit the details above and click Update Product.", false);
        }

        protected void GridViewProducts_RowDeleting(object sender, GridViewDeleteEventArgs e)
        {
            int productId = Convert.ToInt32(GridViewProducts.DataKeys[e.RowIndex].Value);

            try
            {
                repository.DeleteProduct(productId);
                LoadProducts();
                ClearForm();
                ShowMessage("Product deleted successfully.", false);
            }
            catch (Exception)
            {
                ShowMessage("The product could not be deleted. Please try again.", true);
            }

            e.Cancel = true;
        }

        private void ShowMessage(string message, bool isError)
        {
            lblMessage.Text = message;
            lblMessage.CssClass = isError ? "message error" : "message success";
        }
    }
}
