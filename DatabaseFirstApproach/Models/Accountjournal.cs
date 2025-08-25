using System;
using System.Collections.Generic;

namespace DatabaseFirstApproach.Models;

public partial class Accountjournal
{
    public long UniqueId { get; set; }

    public string EntryType { get; set; } = null!;

    public long? EntryNo { get; set; }

    public int? EntryLineNo { get; set; }

    public DateOnly EntryDate { get; set; }

    public string EntryName { get; set; } = null!;

    public string GroupId { get; set; } = null!;

    public string AccountName { get; set; } = null!;

    public string Description { get; set; } = null!;

    public string Reference { get; set; } = null!;

    public string Branch { get; set; } = null!;

    public int? TerminalNo { get; set; }

    public double? Debit { get; set; }

    public double? Credit { get; set; }

    public double? AccountBalance { get; set; }

    public string Status { get; set; } = null!;

    public string Cleared { get; set; } = null!;

    public int? Clearingref { get; set; }

    public string Costcenter { get; set; } = null!;

    public string Accountno { get; set; } = null!;

    public string Costcenterdesc { get; set; } = null!;

    public string Linetype { get; set; } = null!;

    public int? LinetypeTransno { get; set; }

    public string ItemId { get; set; } = null!;

    public string? ItemDesc { get; set; }

    public string Unit { get; set; } = null!;

    public double? QtyIn { get; set; }

    public double? QtyOut { get; set; }

    public double? QtyPerBaseUnit { get; set; }

    public double? QtyBalanceInBaseUnit { get; set; }

    public double? Cost { get; set; }

    public double? Price { get; set; }

    public double? Discrate { get; set; }

    public double? Discamt { get; set; }

    public double? TotalCost { get; set; }

    public double? TotalPrice { get; set; }

    public double? Received { get; set; }

    public decimal Delivered { get; set; }

    public string TaxId { get; set; } = null!;

    public string TaxAccount { get; set; } = null!;

    public string TaxType { get; set; } = null!;

    public double? TaxRate { get; set; }

    public double? TaxTotal { get; set; }

    public double? SubTotal { get; set; }

    public string? Serial { get; set; }

    public string Chassis { get; set; } = null!;

    public string Engine { get; set; } = null!;

    public string Itemtype { get; set; } = null!;

    public int? Serialstatus { get; set; }

    public DateOnly Expirydate { get; set; }

    public string Batchno { get; set; } = null!;

    public string Itemcolor { get; set; } = null!;

    public int? Converted { get; set; }

    public string Vattype { get; set; } = null!;

    public double? Vatable { get; set; }

    public double? Exempt { get; set; }

    public double? Nonvatable { get; set; }

    public double? Zerorated { get; set; }

    public string IncomeAccount { get; set; } = null!;

    public string CogsAccount { get; set; } = null!;

    public string InventoryAccount { get; set; } = null!;

    public string? JobNo { get; set; }

    public string JobDesc { get; set; } = null!;

    public string NameType { get; set; } = null!;

    public string Docref { get; set; } = null!;

    public string NameDesc { get; set; } = null!;

    public decimal? Length { get; set; }

    public decimal? Width { get; set; }

    public decimal? Area { get; set; }

    public decimal? Perimeter { get; set; }

    public string Fgid { get; set; } = null!;

    public string Illumination { get; set; } = null!;

    public string Size { get; set; } = null!;

    public string Face { get; set; } = null!;

    public DateOnly EndDate { get; set; }

    public string Location { get; set; } = null!;

    public double? Principal { get; set; }

    public double? Interest { get; set; }

    public double? Penalty { get; set; }

    public double? TotalLoanAmount { get; set; }

    public double? PenaltyRate { get; set; }

    public int? PenaltyTerm { get; set; }

    public string PenaltyPeriod { get; set; } = null!;

    public string Bank { get; set; } = null!;

    public string CheckNumber { get; set; } = null!;

    public string Amountinwords { get; set; } = null!;

    public DateOnly VoucherDate { get; set; }

    public string ShipTo { get; set; } = null!;

    public string ShipToName { get; set; } = null!;

    public string Clerk { get; set; } = null!;

    public decimal? Requested { get; set; }

    public TimeOnly? EntryTime { get; set; }

    public string Prodno { get; set; } = null!;

    public string Dispensed { get; set; } = null!;

    public int PrevReading { get; set; }

    public int CurrReading { get; set; }

    public int Consumption { get; set; }

    public string Memo { get; set; } = null!;

    public string Mobilization { get; set; } = null!;

    public string RoomId { get; set; } = null!;

    public DateOnly DateStart { get; set; }

    public decimal WtaxRate { get; set; }

    public decimal WtaxAmount { get; set; }

    public string BlockNo { get; set; } = null!;

    public string LotNo { get; set; } = null!;

    public int InterestDays { get; set; }

    public decimal DailyInterest { get; set; }

    public decimal InterestRate { get; set; }

    public int InterestPeriodStart { get; set; }

    public int LoanNoOfPayments { get; set; }

    public int LoanPaymentsInterval { get; set; }

    public string LoanPaymentsTerm { get; set; } = null!;

    public decimal Savings { get; set; }

    public decimal Cbu { get; set; }

    public string Collector { get; set; } = null!;

    public decimal Insurance { get; set; }

    public decimal Commission { get; set; }

    public decimal CollectorFee { get; set; }

    public string CompanyId { get; set; } = null!;
}
