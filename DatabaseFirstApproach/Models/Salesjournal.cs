using System;
using System.Collections.Generic;

namespace DatabaseFirstApproach.Models;

public partial class Salesjournal
{
    public long TransNo { get; set; }

    public string? SaleType { get; set; }

    public DateOnly? TransDate { get; set; }

    public DateOnly? DueDate { get; set; }

    public string? Costcenter { get; set; }

    public string? Reference { get; set; }

    public string? Docref { get; set; }

    public string? Externalref { get; set; }

    public string? Customer { get; set; }

    public string? CustomerName { get; set; }

    public string? Customergroup { get; set; }

    public string? Branch { get; set; }

    public double? SubTotal { get; set; }

    public double? TotalTax { get; set; }

    public double? GrossTotal { get; set; }

    public string? Status { get; set; }

    public string? JobNo { get; set; }

    public string? JobDesc { get; set; }

    public int? ReprintCount { get; set; }

    public string? Notes { get; set; }

    public string? Remarks { get; set; }

    public string? DeliveryAddress { get; set; }

    public string? Location { get; set; }

    public string? Voyage { get; set; }

    public string? Passenger { get; set; }

    public string? Age { get; set; }

    public string? Gender { get; set; }

    public string? Agent { get; set; }

    public DateOnly? DeliveryDate { get; set; }

    public string? EmpDriver { get; set; }

    public string? ApprovedBy { get; set; }

    public DateOnly? ApproveDate { get; set; }

    public TimeOnly? OrderTime { get; set; }

    public TimeOnly? PostTime { get; set; }

    public string? DiscountType { get; set; }

    public decimal? DiscountAmount { get; set; }

    public string? TenderType { get; set; }

    public string? CustomerPo { get; set; }

    public string? DineTake { get; set; }

    public string Dispensed { get; set; } = null!;

    public string TenderReference { get; set; } = null!;

    public string ContactPerson { get; set; } = null!;

    public string ContactNumber { get; set; } = null!;

    public decimal InvVatRate { get; set; }

    public string SaleTaxMethod { get; set; } = null!;

    public string InvTaxId { get; set; } = null!;

    public string InvTaxType { get; set; } = null!;

    public string Wtaxaccount { get; set; } = null!;

    public decimal Wtaxrate { get; set; }

    public decimal Wtaxamt { get; set; }

    public decimal Netpayable { get; set; }

    public string Imagelocation { get; set; } = null!;

    public string InvoiceType { get; set; } = null!;

    public string Collector { get; set; } = null!;

    public DateOnly LastPaymentDate { get; set; }

    public int NoOfPayments { get; set; }

    public string? Firstname { get; set; }

    public string? Lastname { get; set; }

    public string? ChargeAccount { get; set; }

    public DateOnly? BeneficiaryBday { get; set; }

    public string? BeneficiaryRelationship { get; set; }

    public string? BeneficiaryGender { get; set; }

    public string? BeneficiaryContact { get; set; }

    public string? AssignFirstname { get; set; }

    public string AssignLastname { get; set; } = null!;

    public DateOnly? AssignDate { get; set; }

    public DateOnly? ClaimDate { get; set; }

    public string? DeceaseStatus { get; set; }

    public DateOnly? DeceaseDate { get; set; }

    public string CompanyId { get; set; } = null!;

    public decimal Vatsales { get; set; }

    public decimal Zerosales { get; set; }

    public decimal Exemptsales { get; set; }

    public string Zeroexempt { get; set; } = null!;

    public string PayorName { get; set; } = null!;

    public string PayorAddress { get; set; } = null!;

    public string PayorRelationship { get; set; } = null!;

    public string PayorMobile { get; set; } = null!;

    public string ViewingPlace { get; set; } = null!;

    public string IntermentPlace { get; set; } = null!;

    public string ContactRelationship { get; set; } = null!;

    public string DeceasedAge { get; set; } = null!;
}
