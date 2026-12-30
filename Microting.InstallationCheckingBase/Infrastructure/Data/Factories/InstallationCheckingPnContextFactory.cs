// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
using System;
using System.Linq;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Pomelo.EntityFrameworkCore.MySql.Infrastructure;

namespace Microting.InstallationCheckingBase.Infrastructure.Data.Factories
{
    public class InstallationCheckingPnContextFactory : IDesignTimeDbContextFactory<InstallationCheckingPnDbContext>
    {
        public InstallationCheckingPnDbContext CreateDbContext(string[] args)
        {
            var defaultCs =
                "Server = localhost; port = 3306; Database = installationchecking-pn; user = root; Convert Zero Datetime = true;";
            var optionsBuilder = new DbContextOptionsBuilder<InstallationCheckingPnDbContext>();
            optionsBuilder.UseMySql(args.Any() ? args[0] : defaultCs, new MariaDbServerVersion(
                new Version(10, 4, 0)), mySqlOptionsAction: builder =>
            {
                builder.EnableRetryOnFailure();
            });

            return new InstallationCheckingPnDbContext(optionsBuilder.Options);

            // dotnet ef migrations add InitialCreate --project Microting.InstallationCheckingBase --startup-project DBMigrator

        }
    }
}