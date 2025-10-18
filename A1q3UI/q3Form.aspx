<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="q3Form.aspx.cs" Inherits="A1q3UI.q3Form" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Service Consumer</title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <h3>Temperature Conversion</h3>
            Celsius: 
            <asp:TextBox ID="txtCelsius" runat="server"></asp:TextBox>
            <asp:Button ID="btnCtoF" runat="server" Text="To Fahrenheit" OnClick="btnCtoF_Click" />
            <asp:Label ID="lblFahrenheitResult" runat="server" Text=""></asp:Label>
            <br /><br />

            Fahrenheit: 
            <asp:TextBox ID="txtFahrenheit" runat="server"></asp:TextBox>
            <asp:Button ID="btnFtoC" runat="server" Text="To Celsius" OnClick="btnFtoC_Click" />
            <asp:Label ID="lblCelsiusResult" runat="server" Text=""></asp:Label>
            <br /><br />

            <!-- Number Sorting -->
            <h3>Number Sorting</h3>
            Numbers (comma-separated): 
            <asp:TextBox ID="txtNumbers" runat="server" Width="250px"></asp:TextBox>
            <asp:Button ID="btnSort" runat="server" Text="Sort" OnClick="btnSort_Click" />
            <asp:Label ID="lblSortedResult" runat="server" Text=""></asp:Label>
        </div>
    </form>
</body>
</html>
