using System;
using System.Windows.Forms;

namespace ConfigEditor
{
    static class Program
    {
        [STAThread]
        static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);

            // Loop the login → editor flow so the title-bar "Log Out" button
            // can drop the operator back to the sign-in screen without quitting
            // the process. ConfigEditorForm.LogoutRequested is the signal: when
            // true after Application.Run returns, show the login dialog again;
            // when false (Close button or Alt+F4), exit the app for real.
            while (true)
            {
                using (var login = new LoginForm())
                {
                    // The login form validates credentials against App.config
                    // (AdminUsername / AdminPassword) via AppConfigService.
                    // Cancelling the dialog quits the app.
                    if (login.ShowDialog() != DialogResult.OK)
                        return;
                }

                var editor = new ConfigEditorForm();
                Application.Run(editor);

                if (!editor.LogoutRequested) return;
                // Otherwise loop -- show the login dialog again.
            }
        }
    }
}
