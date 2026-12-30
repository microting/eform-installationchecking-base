// Copyright (c) 2007 - 2019 Microting A/S
// Licensed under the Microting Noncommercial License 1.0.0. Companies and public bodies need a contract.
// See LICENSE and COMMERCIAL-LICENSE.md.
using System;
using System.ComponentModel.DataAnnotations.Schema;
using Microting.eFormApi.BasePn.Infrastructure.Database.Base;
using Microting.InstallationCheckingBase.Infrastructure.Enums;

namespace Microting.InstallationCheckingBase.Infrastructure.Data.Entities
{
    public class InstallationVersion : BaseEntity
    {
        public string CadastralNumber { get; set; }
        public string CadastralType { get; set; }
        public string PropertyNumber { get; set; }
        public string ApartmentNumber { get; set; }
        public int? LivingFloorsNumber { get; set; }
        public int? YearBuilt { get; set; }

        public string CompanyName { get; set; }
        public string CompanyAddress { get; set; }
        public string CompanyAddress2 { get; set; }
        public string ZipCode { get; set; }
        public string CityName { get; set; }
        public string CountryCode { get; set; }

        public InstallationType Type { get; set; }
        public InstallationState State { get; set; }

        public DateTime? DateInstall { get; set; }
        public DateTime? DateRemove { get; set; }
        public DateTime? DateActRemove { get; set; }

        public int? InstallationEmployeeId { get; set; }
        public int? RemovalEmployeeId { get; set; }
        public int? CustomerId { get; set; }
        public int? InstallationSdkCaseId { get; set; }
        public int? RemovalSdkCaseId { get; set; }
        public int? RemovalFormId { get; set; }
        public string InstallationImageName { get; set; }

        [ForeignKey("Installation")]
        public int InstallationId { get; set; }
        public virtual Installation Installation { get; set; }
    }
}
