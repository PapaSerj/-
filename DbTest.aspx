
<%@ Page Language="C#" AutoEventWireup="true"
    CodeBehind="DbTest.aspx.cs"
    Inherits="Prokat_Nastolnix_Game.DbTest" %>

<!DOCTYPE html>

<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Проверка подключения к PostgreSQL</title>
</head>
<body>
    <form id="form1" runat="server">

        <h2>Проверка подключения к базе данных</h2>

        <asp:Label
            ID="lblResult"
            runat="server"
            Font-Size="Large">
        </asp:Label>

    </form>
</body>
</html>

