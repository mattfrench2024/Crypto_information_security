using CryptoWinForms.Services;

namespace CryptoWinForms;

public partial class Form1 : Form
{
    private readonly ICryptoService _crypto;

    public Form1()
    {
        InitializeComponent();
        _crypto = new CryptoService();
        
        // Event Wiring
        btnAesEncrypt.Click += BtnAesEncrypt_Click;
        btnAesDecrypt.Click += BtnAesDecrypt_Click;
        
        btnRsaGenerate.Click += BtnRsaGenerate_Click;
        btnRsaEncrypt.Click += BtnRsaEncrypt_Click;
        btnRsaDecrypt.Click += BtnRsaDecrypt_Click;
    }

    // --- AES Handlers ---
    private void BtnAesEncrypt_Click(object? sender, EventArgs e)
    {
        try
        {
            var text = txtAesInput.Text;
            var pass = txtAesPassword.Text;

            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("Por favor, preencha o texto e a senha.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var (cipher, iv) = _crypto.AesEncrypt(text, pass);
            txtAesResult.Text = cipher;
            txtAesIV.Text = iv;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao criptografar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnAesDecrypt_Click(object? sender, EventArgs e)
    {
        try
        {
            var cipher = txtAesResult.Text;
            var iv = txtAesIV.Text;
            var pass = txtAesPassword.Text;

            if (string.IsNullOrEmpty(cipher) || string.IsNullOrEmpty(iv) || string.IsNullOrEmpty(pass))
            {
                MessageBox.Show("É necessário ter o Texto Cifrado (Resultado), o IV e a Senha preenchidos.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var plain = _crypto.AesDecrypt(cipher, iv, pass);
            MessageBox.Show($"Texto Descriptografado:\n\n{plain}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao descriptografar: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    // --- RSA Handlers ---
    private void BtnRsaGenerate_Click(object? sender, EventArgs e)
    {
        try
        {
            var keys = _crypto.RsaGenerateKeys();
            txtRsaPublicKey.Text = keys.PublicKey;
            txtRsaPrivateKey.Text = keys.PrivateKey;
            MessageBox.Show("Par de chaves gerado com sucesso!", "RSA", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao gerar chaves: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRsaEncrypt_Click(object? sender, EventArgs e)
    {
        try
        {
            var text = txtRsaInput.Text;
            var pubKey = txtRsaPublicKey.Text;

            if (string.IsNullOrEmpty(text) || string.IsNullOrEmpty(pubKey))
            {
                MessageBox.Show("Preencha o texto e gere (ou cole) a chave pública.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var cipher = _crypto.RsaEncrypt(text, pubKey);
            txtRsaResult.Text = cipher;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao criptografar RSA: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void BtnRsaDecrypt_Click(object? sender, EventArgs e)
    {
        try
        {
            var cipher = txtRsaResult.Text;
            var privKey = txtRsaPrivateKey.Text;

            if (string.IsNullOrEmpty(cipher) || string.IsNullOrEmpty(privKey))
            {
                MessageBox.Show("É necessário o texto cifrado e a chave privada.", "Aviso", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var plain = _crypto.RsaDecrypt(cipher, privKey);
            MessageBox.Show($"Texto Descriptografado:\n\n{plain}", "Sucesso", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Erro ao descriptografar RSA: {ex.Message}", "Erro", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
