<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Reindex.aspx.cs" Inherits="Prokat_Nastolnix_Game.Reindex" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <meta charset="utf-8" />
    <title>Переиндексация БД</title>
    <style>
        body { font-family: Arial; margin: 20px; background: #faf8f3; }
        .container { max-width: 600px; margin: 0 auto; background: white; padding: 20px; border-radius: 8px; }
        h1 { color: #789477; }
        .message { margin: 10px 0; padding: 10px; border-radius: 4px; }
        .success { background: #d4edda; color: #155724; }
        .error { background: #f8d7da; color: #721c24; }
        .info { background: #d1ecf1; color: #0c5460; }
        button { background: #789477; color: white; padding: 10px 20px; border: none; border-radius: 4px; cursor: pointer; }
        button:hover { background: #666; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="container">
            <h1>🔄 Переиндексация БД</h1>
            <p>Эта страница очистит и переиндексирует данные в БД с правильной кодировкой UTF-8.</p>
            
            <asp:Button ID="btnReindex" runat="server" Text="Начать переиндексацию" OnClick="BtnReindex_Click" />
            
            <div id="messages" runat="server"></div>
        </div>
    </form>
</body>
</html>