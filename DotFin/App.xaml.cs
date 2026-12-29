using DotFinData.Data;
using Microsoft.EntityFrameworkCore;

namespace DotFin
{
    public partial class App : Application
    {
        public App(IDbContextFactory<AppDbContext> dbFactory)
        {
            InitializeComponent();

            using var db = dbFactory.CreateDbContext();
            db.Database.Migrate();
        }

        protected override Window CreateWindow(IActivationState? activationState)
        {
            return new Window(new AppShell());
        }
    }
}