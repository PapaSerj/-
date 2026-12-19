<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Debug.aspx.cs" Inherits="Prokat_Nastolnix_Game.Debug" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <meta charset="utf-8" />
    <title>Отладка подключения</title>
    <style>
        body { font-family: Arial; margin: 20px; }
        .success { color: green; font-weight: bold; }
        .error { color: red; font-weight: bold; }
        .info { color: blue; }
        pre { background: #f0f0f0; padding: 10px; border-radius: 5px; }
    </style>
</head>
<body>
    <h1>🔍 Отладка подключения к БД</h1>
    <form id="form1" runat="server">
        <asp:Label ID="lblResult" runat="server"></asp:Label>
    </form>
</body>
</html>