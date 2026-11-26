<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Inventory.aspx.cs" Inherits="Practical_08_Inventory_Management.Inventory" %>
<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Inventory Management System</title>
    <link href="Styles/site.css" rel="stylesheet" />
</head>
<body>
<form id="form1" runat="server">
    <main class="container">
        <header>
            <p class="eyebrow">Practical 8 · ADO.NET CRUD</p>
            <h1>Inventory Management System</h1>
            <p class="subtitle">Add, view, update, and delete product records.</p>
        </header>

        <asp:HiddenField ID="hfProductId" runat="server" />

        <section class="panel">
            <h2>Product Details</h2>
            <div class="form-grid">
                <div class="field">
                    <label for="<%= txtProductName.ClientID %>">Product Name</label>
                    <asp:TextBox ID="txtProductName" runat="server" MaxLength="100" />
                </div>
                <div class="field">
                    <label for="<%= txtCategory.ClientID %>">Category</label>
                    <asp:TextBox ID="txtCategory" runat="server" MaxLength="50" />
                </div>
                <div class="field">
                    <label for="<%= txtPrice.ClientID %>">Price</label>
                    <asp:TextBox ID="txtPrice" runat="server" TextMode="Number" />
                </div>
                <div class="field">
                    <label for="<%= txtQuantity.ClientID %>">Quantity</label>
                    <asp:TextBox ID="txtQuantity" runat="server" TextMode="Number" />
                </div>
            </div>
            <div class="actions">
                <asp:Button ID="btnAddProduct" runat="server" Text="Add Product"
                    CssClass="button primary" OnClick="btnAddProduct_Click" />
                <asp:Button ID="btnClear" runat="server" Text="Clear"
                    CssClass="button secondary" CausesValidation="false" OnClick="btnClear_Click" />
            </div>
            <asp:Label ID="lblMessage" runat="server" EnableViewState="false" />
        </section>

        <section class="panel">
            <h2>Product Inventory</h2>
            <asp:GridView ID="GridViewProducts" runat="server" AutoGenerateColumns="False"
                DataKeyNames="ProductId" CssClass="data-grid" GridLines="None"
                EmptyDataText="No products found. Add a product to get started."
                OnSelectedIndexChanged="GridViewProducts_SelectedIndexChanged"
                OnRowDeleting="GridViewProducts_RowDeleting">
                <Columns>
                    <asp:BoundField DataField="ProductId" HeaderText="ID" />
                    <asp:BoundField DataField="ProductName" HeaderText="Product Name" />
                    <asp:BoundField DataField="Category" HeaderText="Category" />
                    <asp:BoundField DataField="Price" HeaderText="Price" DataFormatString="{0:0.00}" />
                    <asp:BoundField DataField="Quantity" HeaderText="Quantity" />
                    <asp:CommandField ShowSelectButton="true" SelectText="Edit" />
                    <asp:CommandField ShowDeleteButton="true" DeleteText="Delete" />
                </Columns>
            </asp:GridView>
        </section>
    </main>
</form>
</body>
</html>
