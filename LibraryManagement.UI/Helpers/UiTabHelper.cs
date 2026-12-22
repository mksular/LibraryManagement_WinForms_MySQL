using System.Drawing;
using System.Linq;
using System.Windows.Forms;

namespace LibraryManagement.UI.Helpers
{
    public static class UiTabHelper
    {
        public static void ApplyTabSpacing(TabControl tabs, int topGap = 14, int sidePadding = 14)
        {
            tabs.Padding = new Point(14, 7);
            tabs.Multiline = true;
            tabs.Font = new Font("Segoe UI", 9F);

            foreach (TabPage page in tabs.TabPages)
            {
                page.BackColor = Color.White;
                page.Padding = new Padding(sidePadding, 6, sidePadding, 12);

                var hasDockedTopOrFill = page.Controls
                    .Cast<Control>()
                    .Any(c => c.Dock == DockStyle.Top || c.Dock == DockStyle.Fill);

                if (hasDockedTopOrFill)
                {
                    var topSpacer = new Panel
                    {
                        Dock = DockStyle.Top,
                        Height = topGap,
                        BackColor = Color.White
                    };
                    page.Controls.Add(topSpacer);
                }
            }
        }
    }
}
