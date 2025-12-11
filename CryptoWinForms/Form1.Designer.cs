namespace CryptoWinForms;

partial class Form1
{
    private System.ComponentModel.IContainer components = null;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        this.components = new System.ComponentModel.Container();
        this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
        this.ClientSize = new System.Drawing.Size(800, 600);
        this.Text = "Demonstração de Criptografia - Segurança da Informação";
        
        // Settings for Fixed Size and Center Screen
        this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
        this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
        this.MaximizeBox = false;
        
        this.BackColor = System.Drawing.Color.FromArgb(240, 242, 245);

        // Styling Variables
        var fontHeader = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
        var fontLabel = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point);
        var fontInput = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.GraphicsUnit.Point);
        var colorPrimary = System.Drawing.Color.FromArgb(75, 57, 239); // Deep Purple/Blue
        var colorTextWhite = System.Drawing.Color.White;

        // Custom function to style buttons
        System.Windows.Forms.Button CreateStyledButton(string text, int x, int y)
        {
            var btn = new System.Windows.Forms.Button();
            btn.Text = text;
            btn.Location = new System.Drawing.Point(x, y);
            btn.Size = new System.Drawing.Size(120, 35);
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.BackColor = colorPrimary;
            btn.ForeColor = colorTextWhite;
            btn.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
            return btn;
        }

        // --- Tab Control ---
        this.tabControl1 = new System.Windows.Forms.TabControl();
        this.tabControl1.Location = new System.Drawing.Point(20, 20);
        this.tabControl1.Size = new System.Drawing.Size(760, 560);
        this.tabControl1.Font = fontLabel;
        
        // --- AES Tab ---
        this.tabAes = new System.Windows.Forms.TabPage("Simétrica (AES)");
        this.tabAes.BackColor = System.Drawing.Color.White;
        this.tabAes.Padding = new System.Windows.Forms.Padding(20);

        // AES Controls
        var lblAesHeader = new System.Windows.Forms.Label { Text = "Criptografia Simétrica (AES)", Location = new System.Drawing.Point(20, 20), AutoSize = true, Font = fontHeader, ForeColor = colorPrimary };
        
        var lblAesPlain = new System.Windows.Forms.Label { Text = "Texto Original:", Location = new System.Drawing.Point(20, 60), AutoSize = true };
        this.txtAesInput = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(20, 85), Size = new System.Drawing.Size(700, 30), Font = fontInput };

        var lblAesPass = new System.Windows.Forms.Label { Text = "Senha (Chave):", Location = new System.Drawing.Point(20, 125), AutoSize = true };
        this.txtAesPassword = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(20, 150), Size = new System.Drawing.Size(300, 30), Font = fontInput, PasswordChar = '●' };

        this.btnAesEncrypt = CreateStyledButton("Criptografar", 20, 200);
        this.btnAesDecrypt = CreateStyledButton("Descriptografar", 150, 200);

        var lblAesIV = new System.Windows.Forms.Label { Text = "Vetor de Inicialização (IV - Base64):", Location = new System.Drawing.Point(20, 250), AutoSize = true };
        this.txtAesIV = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(20, 275), Size = new System.Drawing.Size(700, 30), Font = fontInput, ReadOnly = false };
        
        var lblAesResult = new System.Windows.Forms.Label { Text = "Resultado (Cifrado/Decifrado):", Location = new System.Drawing.Point(20, 315), AutoSize = true };
        this.txtAesResult = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(20, 340), Size = new System.Drawing.Size(700, 150), Font = fontInput, Multiline = true, ScrollBars = System.Windows.Forms.ScrollBars.Vertical };

        this.tabAes.Controls.AddRange(new System.Windows.Forms.Control[] { lblAesHeader, lblAesPlain, txtAesInput, lblAesPass, txtAesPassword, btnAesEncrypt, btnAesDecrypt, lblAesIV, txtAesIV, lblAesResult, txtAesResult });

        // --- RSA Tab ---
        this.tabRsa = new System.Windows.Forms.TabPage("Assimétrica (RSA)");
        this.tabRsa.BackColor = System.Drawing.Color.White;
        this.tabRsa.Padding = new System.Windows.Forms.Padding(20);

        // RSA Controls
        var lblRsaHeader = new System.Windows.Forms.Label { Text = "Criptografia Assimétrica (RSA)", Location = new System.Drawing.Point(20, 20), AutoSize = true, Font = fontHeader, ForeColor = colorPrimary };

        this.btnRsaGenerate = CreateStyledButton("Gerar Chaves", 20, 60);
        this.btnRsaGenerate.Width = 150;

        var lblRsaPublic = new System.Windows.Forms.Label { Text = "Chave Pública (Distribuída):", Location = new System.Drawing.Point(20, 110), AutoSize = true };
        this.txtRsaPublicKey = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(20, 135), Size = new System.Drawing.Size(340, 100), Font = new System.Drawing.Font("Consolas", 9F), Multiline = true, ScrollBars = System.Windows.Forms.ScrollBars.Vertical, ReadOnly = true };

        var lblRsaPrivate = new System.Windows.Forms.Label { Text = "Chave Privada (Secreta):", Location = new System.Drawing.Point(380, 110), AutoSize = true };
        this.txtRsaPrivateKey = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(380, 135), Size = new System.Drawing.Size(340, 100), Font = new System.Drawing.Font("Consolas", 9F), Multiline = true, ScrollBars = System.Windows.Forms.ScrollBars.Vertical, ReadOnly = true };

        var lblRsaInput = new System.Windows.Forms.Label { Text = "Texto:", Location = new System.Drawing.Point(20, 250), AutoSize = true };
        this.txtRsaInput = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(20, 275), Size = new System.Drawing.Size(700, 30), Font = fontInput };

        this.btnRsaEncrypt = CreateStyledButton("Criptografar", 20, 320);
        this.btnRsaDecrypt = CreateStyledButton("Descriptografar", 150, 320);

        var lblRsaResult = new System.Windows.Forms.Label { Text = "Resultado:", Location = new System.Drawing.Point(20, 370), AutoSize = true };
        this.txtRsaResult = new System.Windows.Forms.TextBox { Location = new System.Drawing.Point(20, 395), Size = new System.Drawing.Size(700, 100), Font = fontInput, Multiline = true, ScrollBars = System.Windows.Forms.ScrollBars.Vertical };

        this.tabRsa.Controls.AddRange(new System.Windows.Forms.Control[] { lblRsaHeader, btnRsaGenerate, lblRsaPublic, txtRsaPublicKey, lblRsaPrivate, txtRsaPrivateKey, lblRsaInput, txtRsaInput, btnRsaEncrypt, btnRsaDecrypt, lblRsaResult, txtRsaResult });

        // Add Tabs
        this.tabControl1.Controls.Add(this.tabAes);
        this.tabControl1.Controls.Add(this.tabRsa);

        this.Controls.Add(this.tabControl1);
    }

    private System.Windows.Forms.TabControl tabControl1;
    
    // AES References
    private System.Windows.Forms.TabPage tabAes;
    private System.Windows.Forms.TextBox txtAesInput;
    private System.Windows.Forms.TextBox txtAesPassword;
    private System.Windows.Forms.TextBox txtAesIV;
    private System.Windows.Forms.TextBox txtAesResult;
    private System.Windows.Forms.Button btnAesEncrypt;
    private System.Windows.Forms.Button btnAesDecrypt;

    // RSA References
    private System.Windows.Forms.TabPage tabRsa;
    private System.Windows.Forms.TextBox txtRsaPublicKey;
    private System.Windows.Forms.TextBox txtRsaPrivateKey;
    private System.Windows.Forms.TextBox txtRsaInput;
    private System.Windows.Forms.TextBox txtRsaResult;
    private System.Windows.Forms.Button btnRsaGenerate;
    private System.Windows.Forms.Button btnRsaEncrypt;
    private System.Windows.Forms.Button btnRsaDecrypt;
}
