using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;
using Pomelo.EntityFrameworkCore.MySql.Scaffolding.Internal;

namespace DatabaseFirstApproach.Models;

public partial class ArsenesoKoinoniaContext : DbContext
{
    public ArsenesoKoinoniaContext()
    {
    }

    public ArsenesoKoinoniaContext(DbContextOptions<ArsenesoKoinoniaContext> options)
        : base(options)
    {
    }

    public virtual DbSet<Accountjournal> Accountjournals { get; set; }

    public virtual DbSet<Salesjournal> Salesjournals { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseMySql("server=localhost;database=arseneso_koinonia;uid=root;pwd=root", Microsoft.EntityFrameworkCore.ServerVersion.Parse("8.0.41-mysql"));

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder
            .UseCollation("utf8mb4_0900_ai_ci")
            .HasCharSet("utf8mb4");

        modelBuilder.Entity<Accountjournal>(entity =>
        {
            entity.HasKey(e => e.UniqueId).HasName("PRIMARY");

            entity
                .ToTable("accountjournal")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.EntryNo, "entry_no");

            entity.HasIndex(e => e.EntryType, "entry_type");

            entity.HasIndex(e => e.UniqueId, "unique_id");

            entity.Property(e => e.UniqueId).HasColumnName("unique_id");
            entity.Property(e => e.AccountBalance).HasDefaultValueSql("'0'");
            entity.Property(e => e.AccountName)
                .HasMaxLength(100)
                .HasDefaultValueSql("''");
            entity.Property(e => e.Accountno)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("accountno");
            entity.Property(e => e.Amountinwords)
                .HasMaxLength(500)
                .HasDefaultValueSql("''")
                .HasColumnName("amountinwords");
            entity.Property(e => e.Area)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("area");
            entity.Property(e => e.Bank)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("bank");
            entity.Property(e => e.Batchno)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("batchno");
            entity.Property(e => e.BlockNo)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("block_no");
            entity.Property(e => e.Branch)
                .HasMaxLength(100)
                .HasDefaultValueSql("''");
            entity.Property(e => e.Cbu)
                .HasPrecision(12, 2)
                .HasColumnName("cbu");
            entity.Property(e => e.Chassis)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("chassis");
            entity.Property(e => e.CheckNumber)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("check_number");
            entity.Property(e => e.Cleared)
                .HasMaxLength(10)
                .HasDefaultValueSql("''")
                .HasColumnName("cleared");
            entity.Property(e => e.Clearingref)
                .HasDefaultValueSql("'0'")
                .HasColumnName("clearingref");
            entity.Property(e => e.Clerk)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("clerk");
            entity.Property(e => e.CogsAccount)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("cogs_account");
            entity.Property(e => e.Collector)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("collector");
            entity.Property(e => e.CollectorFee)
                .HasPrecision(12, 2)
                .HasColumnName("collector_fee");
            entity.Property(e => e.Commission)
                .HasPrecision(12, 2)
                .HasColumnName("commission");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("company_id");
            entity.Property(e => e.Consumption).HasColumnName("consumption");
            entity.Property(e => e.Converted)
                .HasDefaultValueSql("'0'")
                .HasColumnName("converted");
            entity.Property(e => e.Cost).HasDefaultValueSql("'0'");
            entity.Property(e => e.Costcenter)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("costcenter");
            entity.Property(e => e.Costcenterdesc)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("costcenterdesc");
            entity.Property(e => e.Credit).HasDefaultValueSql("'0'");
            entity.Property(e => e.CurrReading).HasColumnName("curr_reading");
            entity.Property(e => e.DailyInterest)
                .HasPrecision(12, 2)
                .HasColumnName("daily_interest");
            entity.Property(e => e.DateStart)
                .HasDefaultValueSql("'2001-01-01'")
                .HasColumnName("date_start");
            entity.Property(e => e.Debit).HasDefaultValueSql("'0'");
            entity.Property(e => e.Delivered)
                .HasPrecision(10)
                .HasColumnName("delivered");
            entity.Property(e => e.Description)
                .HasMaxLength(100)
                .HasDefaultValueSql("''");
            entity.Property(e => e.Discamt).HasDefaultValueSql("'0'");
            entity.Property(e => e.Discrate).HasDefaultValueSql("'0'");
            entity.Property(e => e.Dispensed)
                .HasMaxLength(5)
                .HasDefaultValueSql("''")
                .HasColumnName("dispensed");
            entity.Property(e => e.Docref)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("docref");
            entity.Property(e => e.EndDate)
                .HasDefaultValueSql("'2001-01-01'")
                .HasColumnName("end_date");
            entity.Property(e => e.Engine)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("engine");
            entity.Property(e => e.EntryDate)
                .HasDefaultValueSql("'2001-01-01'")
                .HasColumnName("Entry_Date");
            entity.Property(e => e.EntryLineNo)
                .HasDefaultValueSql("'0'")
                .HasColumnName("Entry_Line_No");
            entity.Property(e => e.EntryName)
                .HasMaxLength(500)
                .HasColumnName("Entry_Name");
            entity.Property(e => e.EntryNo).HasColumnName("Entry_No");
            entity.Property(e => e.EntryTime)
                .HasDefaultValueSql("'00:00:00'")
                .HasColumnType("time")
                .HasColumnName("entry_time");
            entity.Property(e => e.EntryType)
                .HasMaxLength(50)
                .HasDefaultValueSql("''")
                .HasColumnName("Entry_Type");
            entity.Property(e => e.Exempt)
                .HasDefaultValueSql("'0'")
                .HasColumnName("exempt");
            entity.Property(e => e.Expirydate)
                .HasDefaultValueSql("'2001-01-01'")
                .HasColumnName("expirydate");
            entity.Property(e => e.Face)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .HasColumnName("face");
            entity.Property(e => e.Fgid)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("fgid");
            entity.Property(e => e.GroupId)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("group_id");
            entity.Property(e => e.Illumination)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .HasColumnName("illumination");
            entity.Property(e => e.IncomeAccount)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("income_account");
            entity.Property(e => e.Insurance)
                .HasPrecision(12, 2)
                .HasColumnName("insurance");
            entity.Property(e => e.Interest)
                .HasDefaultValueSql("'0'")
                .HasColumnName("interest");
            entity.Property(e => e.InterestDays).HasColumnName("interest_days");
            entity.Property(e => e.InterestPeriodStart).HasColumnName("interest_period_start");
            entity.Property(e => e.InterestRate)
                .HasPrecision(12, 2)
                .HasColumnName("interest_rate");
            entity.Property(e => e.InventoryAccount)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("inventory_account");
            entity.Property(e => e.ItemDesc).HasColumnType("text");
            entity.Property(e => e.ItemId)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("ItemID");
            entity.Property(e => e.Itemcolor)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("itemcolor");
            entity.Property(e => e.Itemtype)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("itemtype");
            entity.Property(e => e.JobDesc)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("job_desc");
            entity.Property(e => e.JobNo)
                .HasMaxLength(100)
                .HasColumnName("job_no");
            entity.Property(e => e.Length)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("length");
            entity.Property(e => e.Linetype)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .HasColumnName("linetype");
            entity.Property(e => e.LinetypeTransno)
                .HasDefaultValueSql("'0'")
                .HasColumnName("linetype_transno");
            entity.Property(e => e.LoanNoOfPayments).HasColumnName("loan_no_of_payments");
            entity.Property(e => e.LoanPaymentsInterval).HasColumnName("loan_payments_interval");
            entity.Property(e => e.LoanPaymentsTerm)
                .HasMaxLength(10)
                .HasDefaultValueSql("''")
                .HasColumnName("loan_payments_term");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("location");
            entity.Property(e => e.LotNo)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("lot_no");
            entity.Property(e => e.Memo)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("memo");
            entity.Property(e => e.Mobilization)
                .HasMaxLength(10)
                .HasDefaultValueSql("''")
                .HasColumnName("mobilization");
            entity.Property(e => e.NameDesc)
                .HasMaxLength(500)
                .HasDefaultValueSql("''")
                .HasColumnName("name_desc");
            entity.Property(e => e.NameType)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .HasColumnName("name_type");
            entity.Property(e => e.Nonvatable)
                .HasDefaultValueSql("'0'")
                .HasColumnName("nonvatable");
            entity.Property(e => e.Penalty)
                .HasDefaultValueSql("'0'")
                .HasColumnName("penalty");
            entity.Property(e => e.PenaltyPeriod)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .HasColumnName("penalty_period");
            entity.Property(e => e.PenaltyRate)
                .HasDefaultValueSql("'0'")
                .HasColumnName("penalty_rate");
            entity.Property(e => e.PenaltyTerm)
                .HasDefaultValueSql("'0'")
                .HasColumnName("penalty_term");
            entity.Property(e => e.Perimeter)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("perimeter");
            entity.Property(e => e.PrevReading).HasColumnName("prev_reading");
            entity.Property(e => e.Price).HasDefaultValueSql("'0'");
            entity.Property(e => e.Principal)
                .HasDefaultValueSql("'0'")
                .HasColumnName("principal");
            entity.Property(e => e.Prodno)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("prodno");
            entity.Property(e => e.QtyBalanceInBaseUnit).HasDefaultValueSql("'0'");
            entity.Property(e => e.QtyIn).HasDefaultValueSql("'0'");
            entity.Property(e => e.QtyOut).HasDefaultValueSql("'0'");
            entity.Property(e => e.QtyPerBaseUnit).HasDefaultValueSql("'1'");
            entity.Property(e => e.Received)
                .HasDefaultValueSql("'0'")
                .HasColumnName("received");
            entity.Property(e => e.Reference)
                .HasMaxLength(100)
                .HasDefaultValueSql("''");
            entity.Property(e => e.Requested)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("requested");
            entity.Property(e => e.RoomId)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("room_id");
            entity.Property(e => e.Savings)
                .HasPrecision(12, 2)
                .HasColumnName("savings");
            entity.Property(e => e.Serial)
                .HasColumnType("text")
                .HasColumnName("serial");
            entity.Property(e => e.Serialstatus)
                .HasDefaultValueSql("'0'")
                .HasColumnName("serialstatus");
            entity.Property(e => e.ShipTo)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("ship_to");
            entity.Property(e => e.ShipToName)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("ship_to_name");
            entity.Property(e => e.Size)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("size");
            entity.Property(e => e.Status)
                .HasMaxLength(10)
                .HasDefaultValueSql("''");
            entity.Property(e => e.SubTotal)
                .HasDefaultValueSql("'0'")
                .HasColumnName("sub_total");
            entity.Property(e => e.TaxAccount)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("tax_account");
            entity.Property(e => e.TaxId)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("tax_id");
            entity.Property(e => e.TaxRate)
                .HasDefaultValueSql("'0'")
                .HasColumnName("tax_rate");
            entity.Property(e => e.TaxTotal)
                .HasDefaultValueSql("'0'")
                .HasColumnName("tax_total");
            entity.Property(e => e.TaxType)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("tax_type");
            entity.Property(e => e.TerminalNo).HasDefaultValueSql("'0'");
            entity.Property(e => e.TotalCost).HasDefaultValueSql("'0'");
            entity.Property(e => e.TotalLoanAmount)
                .HasDefaultValueSql("'0'")
                .HasColumnName("total_loan_amount");
            entity.Property(e => e.TotalPrice).HasDefaultValueSql("'0'");
            entity.Property(e => e.Unit)
                .HasMaxLength(100)
                .HasDefaultValueSql("''");
            entity.Property(e => e.Vatable)
                .HasDefaultValueSql("'0'")
                .HasColumnName("vatable");
            entity.Property(e => e.Vattype)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .HasColumnName("vattype");
            entity.Property(e => e.VoucherDate)
                .HasDefaultValueSql("'2001-01-01'")
                .HasColumnName("voucher_date");
            entity.Property(e => e.Width)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("width");
            entity.Property(e => e.WtaxAmount)
                .HasPrecision(12, 2)
                .HasColumnName("wtax_amount");
            entity.Property(e => e.WtaxRate)
                .HasPrecision(12, 2)
                .HasColumnName("wtax_rate");
            entity.Property(e => e.Zerorated)
                .HasDefaultValueSql("'0'")
                .HasColumnName("zerorated");
        });

        modelBuilder.Entity<Salesjournal>(entity =>
        {
            entity.HasKey(e => e.TransNo).HasName("PRIMARY");

            entity
                .ToTable("salesjournal")
                .HasCharSet("latin1")
                .UseCollation("latin1_swedish_ci");

            entity.HasIndex(e => e.Status, "status");

            entity.HasIndex(e => e.TransNo, "transno");

            entity.Property(e => e.TransNo).ValueGeneratedNever();
            entity.Property(e => e.Age)
                .HasMaxLength(100)
                .HasColumnName("age");
            entity.Property(e => e.Agent)
                .HasMaxLength(100)
                .HasColumnName("agent");
            entity.Property(e => e.ApproveDate).HasColumnName("approve_date");
            entity.Property(e => e.ApprovedBy)
                .HasMaxLength(100)
                .HasColumnName("approved_by");
            entity.Property(e => e.AssignDate).HasColumnName("assign_date");
            entity.Property(e => e.AssignFirstname)
                .HasMaxLength(100)
                .HasColumnName("assign_firstname");
            entity.Property(e => e.AssignLastname)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("assign_lastname");
            entity.Property(e => e.BeneficiaryBday).HasColumnName("beneficiary_bday");
            entity.Property(e => e.BeneficiaryContact)
                .HasMaxLength(100)
                .HasColumnName("beneficiary_contact");
            entity.Property(e => e.BeneficiaryGender)
                .HasMaxLength(10)
                .HasColumnName("beneficiary_gender");
            entity.Property(e => e.BeneficiaryRelationship)
                .HasMaxLength(100)
                .HasColumnName("beneficiary_relationship");
            entity.Property(e => e.Branch).HasMaxLength(100);
            entity.Property(e => e.ChargeAccount)
                .HasMaxLength(100)
                .HasColumnName("charge_account");
            entity.Property(e => e.ClaimDate).HasColumnName("claim_date");
            entity.Property(e => e.Collector)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("collector");
            entity.Property(e => e.CompanyId)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("company_id");
            entity.Property(e => e.ContactNumber)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("contact_number");
            entity.Property(e => e.ContactPerson)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("contact_person");
            entity.Property(e => e.ContactRelationship)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("contact_relationship");
            entity.Property(e => e.Costcenter)
                .HasMaxLength(100)
                .HasColumnName("costcenter");
            entity.Property(e => e.Customer).HasMaxLength(100);
            entity.Property(e => e.CustomerName).HasMaxLength(100);
            entity.Property(e => e.CustomerPo)
                .HasMaxLength(100)
                .HasColumnName("customer_po");
            entity.Property(e => e.Customergroup)
                .HasMaxLength(100)
                .HasColumnName("customergroup");
            entity.Property(e => e.DeceaseDate).HasColumnName("decease_date");
            entity.Property(e => e.DeceaseStatus)
                .HasMaxLength(100)
                .HasColumnName("decease_status");
            entity.Property(e => e.DeceasedAge)
                .HasMaxLength(10)
                .HasDefaultValueSql("''")
                .HasColumnName("deceased_age");
            entity.Property(e => e.DeliveryAddress)
                .HasColumnType("text")
                .HasColumnName("delivery_address");
            entity.Property(e => e.DeliveryDate).HasColumnName("delivery_date");
            entity.Property(e => e.DineTake)
                .HasMaxLength(10)
                .HasDefaultValueSql("'DINE'")
                .HasColumnName("dine_take");
            entity.Property(e => e.DiscountAmount)
                .HasPrecision(12, 2)
                .HasDefaultValueSql("'0.00'")
                .HasColumnName("discount_amount");
            entity.Property(e => e.DiscountType)
                .HasMaxLength(100)
                .HasColumnName("discount_type");
            entity.Property(e => e.Dispensed)
                .HasMaxLength(5)
                .HasDefaultValueSql("''")
                .HasColumnName("dispensed");
            entity.Property(e => e.Docref)
                .HasMaxLength(100)
                .HasColumnName("docref");
            entity.Property(e => e.EmpDriver)
                .HasMaxLength(100)
                .HasColumnName("emp_driver");
            entity.Property(e => e.Exemptsales)
                .HasPrecision(12, 2)
                .HasColumnName("exemptsales");
            entity.Property(e => e.Externalref)
                .HasMaxLength(100)
                .HasColumnName("externalref");
            entity.Property(e => e.Firstname)
                .HasMaxLength(100)
                .HasColumnName("firstname");
            entity.Property(e => e.Gender)
                .HasMaxLength(100)
                .HasColumnName("gender");
            entity.Property(e => e.Imagelocation)
                .HasMaxLength(200)
                .HasDefaultValueSql("''")
                .HasColumnName("imagelocation");
            entity.Property(e => e.IntermentPlace)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("interment_place");
            entity.Property(e => e.InvTaxId)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("inv_tax_id");
            entity.Property(e => e.InvTaxType)
                .HasMaxLength(100)
                .HasDefaultValueSql("'Inclusive'")
                .HasColumnName("inv_tax_type");
            entity.Property(e => e.InvVatRate)
                .HasPrecision(12, 2)
                .HasColumnName("inv_vat_rate");
            entity.Property(e => e.InvoiceType)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("invoice_type");
            entity.Property(e => e.JobDesc)
                .HasMaxLength(100)
                .HasColumnName("job_desc");
            entity.Property(e => e.JobNo)
                .HasMaxLength(100)
                .HasColumnName("job_no");
            entity.Property(e => e.LastPaymentDate)
                .HasDefaultValueSql("'1900-01-01'")
                .HasColumnName("last_payment_date");
            entity.Property(e => e.Lastname)
                .HasMaxLength(100)
                .HasColumnName("lastname");
            entity.Property(e => e.Location)
                .HasMaxLength(100)
                .HasColumnName("location");
            entity.Property(e => e.Netpayable)
                .HasPrecision(12, 2)
                .HasColumnName("netpayable");
            entity.Property(e => e.NoOfPayments).HasColumnName("no_of_payments");
            entity.Property(e => e.Notes)
                .HasColumnType("text")
                .HasColumnName("notes");
            entity.Property(e => e.OrderTime)
                .HasColumnType("time")
                .HasColumnName("order_time");
            entity.Property(e => e.Passenger)
                .HasMaxLength(100)
                .HasColumnName("passenger");
            entity.Property(e => e.PayorAddress)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("payor_address");
            entity.Property(e => e.PayorMobile)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("payor_mobile");
            entity.Property(e => e.PayorName)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("payor_name");
            entity.Property(e => e.PayorRelationship)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("payor_relationship");
            entity.Property(e => e.PostTime)
                .HasColumnType("time")
                .HasColumnName("post_time");
            entity.Property(e => e.Reference).HasMaxLength(50);
            entity.Property(e => e.Remarks)
                .HasMaxLength(200)
                .HasColumnName("remarks");
            entity.Property(e => e.ReprintCount).HasColumnName("reprint_count");
            entity.Property(e => e.SaleTaxMethod)
                .HasMaxLength(20)
                .HasDefaultValueSql("''")
                .HasColumnName("sale_tax_method");
            entity.Property(e => e.SaleType)
                .HasMaxLength(10)
                .HasColumnName("sale_type");
            entity.Property(e => e.Status).HasMaxLength(10);
            entity.Property(e => e.TenderReference)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("tender_reference");
            entity.Property(e => e.TenderType)
                .HasMaxLength(100)
                .HasColumnName("tender_type");
            entity.Property(e => e.Vatsales)
                .HasPrecision(12, 2)
                .HasColumnName("vatsales");
            entity.Property(e => e.ViewingPlace)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("viewing_place");
            entity.Property(e => e.Voyage)
                .HasMaxLength(100)
                .HasColumnName("voyage");
            entity.Property(e => e.Wtaxaccount)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("wtaxaccount");
            entity.Property(e => e.Wtaxamt)
                .HasPrecision(12, 2)
                .HasColumnName("wtaxamt");
            entity.Property(e => e.Wtaxrate)
                .HasPrecision(12, 2)
                .HasColumnName("wtaxrate");
            entity.Property(e => e.Zeroexempt)
                .HasMaxLength(100)
                .HasDefaultValueSql("''")
                .HasColumnName("zeroexempt");
            entity.Property(e => e.Zerosales)
                .HasPrecision(12, 2)
                .HasColumnName("zerosales");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
