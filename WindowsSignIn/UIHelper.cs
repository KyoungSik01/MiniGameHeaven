namespace WindowsSignIn
{
    public static class UIHelper
    {
        public static void SetAcceptButton(this TextBox textBox, Button targetButton)
        {
            textBox.KeyDown += (s, e) =>
            {
                if (e.KeyCode == Keys.Enter)
                {
                    targetButton.PerformClick();
                    e.SuppressKeyPress = true;
                }
            };
        }

        public static void RefreshInput(this TextBox textBox)
        {
            textBox.Clear();
            textBox.Focus();
        }

        public static void BindChildClick(this Control parent, EventHandler handler)
        {
            foreach (Control child in parent.Controls)
            {
                child.Click += handler;

                if (child.HasChildren)
                {
                    child.BindChildClick(handler);
                }
            }
        }
    }
}
