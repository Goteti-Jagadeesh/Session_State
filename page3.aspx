<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="page3.aspx.cs" Inherits="Session_State.page3" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
        <div>
            <table>
                <tr>
                    <td>
                        Name:
                    </td>
                    <td>
                        <asp:TextBox ID="Textbox1" runat="server"></asp:TextBox>
                    </td>
                </tr>
            </table>
             <asp:Button ID="btn1" runat="server" Text="Submit" OnClick="btn1_Click" />
        </div>
    </form>
</body>
</html>
