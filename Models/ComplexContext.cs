using System;
using System.Collections.Generic;
using Microsoft.EntityFrameworkCore;

namespace AspNet10Simple.Models;

public partial class ComplexContext : DbContext
{
    public ComplexContext()
    {
    }

    public ComplexContext(DbContextOptions<ComplexContext> options)
        : base(options)
    {
    }

    public virtual DbSet<CommentLog> CommentLogs { get; set; }

    public virtual DbSet<Contract> Contracts { get; set; }

    public virtual DbSet<Contractor> Contractors { get; set; }

    public virtual DbSet<EfCellCarrier> EfCellCarriers { get; set; }

    public virtual DbSet<EfConfirmatonCode> EfConfirmatonCodes { get; set; }

    public virtual DbSet<EfDblog> EfDblogs { get; set; }

    public virtual DbSet<EfEmailLog> EfEmailLogs { get; set; }

    public virtual DbSet<EfExceptionLog> EfExceptionLogs { get; set; }

    public virtual DbSet<EfGroup> EfGroups { get; set; }

    public virtual DbSet<EfGroupAssignedOu> EfGroupAssignedOus { get; set; }

    public virtual DbSet<EfGroupAssignedRole> EfGroupAssignedRoles { get; set; }

    public virtual DbSet<EfGroupType> EfGroupTypes { get; set; }

    public virtual DbSet<EfOu> EfOus { get; set; }

    public virtual DbSet<EfOuassignedRole> EfOuassignedRoles { get; set; }

    public virtual DbSet<EfPassword> EfPasswords { get; set; }

    public virtual DbSet<EfPermission> EfPermissions { get; set; }

    public virtual DbSet<EfRole> EfRoles { get; set; }

    public virtual DbSet<EfRoleAssignedPermission> EfRoleAssignedPermissions { get; set; }

    public virtual DbSet<EfSetting> EfSettings { get; set; }

    public virtual DbSet<EfUser> EfUsers { get; set; }

    public virtual DbSet<EfUserAssignedCellCarrier> EfUserAssignedCellCarriers { get; set; }

    public virtual DbSet<EfUserAssignedGroup> EfUserAssignedGroups { get; set; }

    public virtual DbSet<EfUserAssignedRole> EfUserAssignedRoles { get; set; }

    public virtual DbSet<EfUserLog> EfUserLogs { get; set; }

    public virtual DbSet<EfUserOu> EfUserOus { get; set; }

    public virtual DbSet<InvioceStatusType> InvioceStatusTypes { get; set; }

    public virtual DbSet<Invoice> Invoices { get; set; }

    public virtual DbSet<InvoiceStatusType> InvoiceStatusTypes { get; set; }

    public virtual DbSet<InvoiceType> InvoiceTypes { get; set; }

    public virtual DbSet<JobOrder> JobOrders { get; set; }

    public virtual DbSet<JobOrderStatusType> JobOrderStatusTypes { get; set; }

    public virtual DbSet<Plant> Plants { get; set; }

    public virtual DbSet<PlantArea> PlantAreas { get; set; }

    public virtual DbSet<WorkItem> WorkItems { get; set; }

    public virtual DbSet<Workflow> Workflows { get; set; }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see https://go.microsoft.com/fwlink/?LinkId=723263.
        => optionsBuilder.UseSqlServer("Server= BWT-2F-0481;Database=Complex;Trusted_Connection=True;TrustServerCertificate=True;");

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<CommentLog>(entity =>
        {
            entity.Property(e => e.CommentLogId).HasColumnName("comment_log_id");
            entity.Property(e => e.CmSectionId).HasColumnName("cm_section_id");
            entity.Property(e => e.Comment).HasColumnName("comment");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_CommentLogs_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
        });

        modelBuilder.Entity<Contract>(entity =>
        {
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.ContractNumber)
                .HasMaxLength(100)
                .HasColumnName("contract_number");
            entity.Property(e => e.ContractRegistrationNumber)
                .HasMaxLength(100)
                .HasColumnName("contract_registration_number");
            entity.Property(e => e.ContractorId).HasColumnName("contractor_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_Contracts_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.RemovedAt).HasColumnName("removed_at");
            entity.Property(e => e.RemovedBy).HasColumnName("removed_by");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
        });

        modelBuilder.Entity<Contractor>(entity =>
        {
            entity.Property(e => e.ContractorId).HasColumnName("contractor_id");
            entity.Property(e => e.ContractorName)
                .HasMaxLength(100)
                .HasColumnName("contractor_name");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_Contractors_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.RemovedAt).HasColumnName("removed_at");
            entity.Property(e => e.RemovedBy).HasColumnName("removed_by");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
        });

        modelBuilder.Entity<EfCellCarrier>(entity =>
        {
            entity.ToTable("efCellCarriers");

            entity.Property(e => e.EfCellCarrierId).HasColumnName("ef_cell_carrier_id");
            entity.Property(e => e.CellCarrierName)
                .HasMaxLength(150)
                .HasColumnName("cell_carrier_name");
            entity.Property(e => e.SmsGateway)
                .HasMaxLength(150)
                .HasColumnName("sms_gateway");
            entity.Property(e => e.SmsNotifications).HasColumnName("sms_notifications");
        });

        modelBuilder.Entity<EfConfirmatonCode>(entity =>
        {
            entity.HasKey(e => e.EfConfirmationCodeId);

            entity.ToTable("efConfirmatonCodes");

            entity.Property(e => e.EfConfirmationCodeId).HasColumnName("ef_confirmation_code_id");
            entity.Property(e => e.Code)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("code");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.EfUserId).HasColumnName("ef_user_id");
            entity.Property(e => e.Type)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("type");
            entity.Property(e => e.Url)
                .HasMaxLength(150)
                .HasColumnName("url");

            entity.HasOne(d => d.EfUser).WithMany(p => p.EfConfirmatonCodes)
                .HasForeignKey(d => d.EfUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efConfirmatonCodes_Users");
        });

        modelBuilder.Entity<EfDblog>(entity =>
        {
            entity.ToTable("efDBLogs");

            entity.Property(e => e.EfDbLogId).HasColumnName("ef_db_log_id");
            entity.Property(e => e.ColumnName).HasColumnName("column_name");
            entity.Property(e => e.ColumnNewValue).HasColumnName("column_new_value");
            entity.Property(e => e.ColumnOldValue).HasColumnName("column_old_value");
            entity.Property(e => e.ColumnType).HasColumnName("column_type");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_efDBLogs_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.TableName).HasColumnName("table_name");
        });

        modelBuilder.Entity<EfEmailLog>(entity =>
        {
            entity.ToTable("efEmailLogs");

            entity.Property(e => e.EfEmailLogId).HasColumnName("ef_email_log_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_efEmailLogs_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.EmailAttachment).HasColumnName("email_attachment");
            entity.Property(e => e.EmailBcc).HasColumnName("email_bcc");
            entity.Property(e => e.EmailBody).HasColumnName("email_body");
            entity.Property(e => e.EmailCc).HasColumnName("email_cc");
            entity.Property(e => e.EmailFrom)
                .HasMaxLength(150)
                .HasColumnName("email_from");
            entity.Property(e => e.EmailSubject)
                .HasMaxLength(150)
                .HasColumnName("email_subject");
            entity.Property(e => e.EmailTo).HasColumnName("email_to");
        });

        modelBuilder.Entity<EfExceptionLog>(entity =>
        {
            entity.ToTable("efExceptionLogs");

            entity.Property(e => e.EfExceptionLogId).HasColumnName("ef_exception_log_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_efExceptionLogs_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.InnerException).HasColumnName("inner_exception");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.StackTrace).HasColumnName("stack_trace");
        });

        modelBuilder.Entity<EfGroup>(entity =>
        {
            entity.ToTable("efGroups");

            entity.Property(e => e.EfGroupId).HasColumnName("ef_group_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .HasColumnName("display_name");
            entity.Property(e => e.EfGroupTypeId).HasColumnName("ef_group_type_id");
            entity.Property(e => e.EmailNotifications).HasColumnName("email_notifications");
            entity.Property(e => e.Enabled).HasColumnName("enabled");
            entity.Property(e => e.GroupName)
                .HasMaxLength(100)
                .HasColumnName("group_name");
            entity.Property(e => e.SmsNotifications).HasColumnName("sms_notifications");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.EfGroupType).WithMany(p => p.EfGroups)
                .HasForeignKey(d => d.EfGroupTypeId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efGroups_efGroupTypes");
        });

        modelBuilder.Entity<EfGroupAssignedOu>(entity =>
        {
            entity.HasKey(e => e.EfGroupAssignedOuId).HasName("PK_UserAssignedFIMGroups");

            entity.ToTable("efGroupAssignedOUs");

            entity.Property(e => e.EfGroupAssignedOuId).HasColumnName("ef_group_assigned_ou_id");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.EfGroupId).HasColumnName("ef_group_id");
            entity.Property(e => e.EfOuId).HasColumnName("ef_ou_id");
        });

        modelBuilder.Entity<EfGroupAssignedRole>(entity =>
        {
            entity.ToTable("efGroupAssignedRoles");

            entity.Property(e => e.EfGroupAssignedRoleId).HasColumnName("ef_group_assigned_role_id");
            entity.Property(e => e.EfGroupId).HasColumnName("ef_group_id");
            entity.Property(e => e.EfRoleId).HasColumnName("ef_role_id");

            entity.HasOne(d => d.EfGroup).WithMany(p => p.EfGroupAssignedRoles)
                .HasForeignKey(d => d.EfGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efGroupAssignedRoles_efGroups");

            entity.HasOne(d => d.EfRole).WithMany(p => p.EfGroupAssignedRoles)
                .HasForeignKey(d => d.EfRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efGroupAssignedRoles_efRoles");
        });

        modelBuilder.Entity<EfGroupType>(entity =>
        {
            entity.ToTable("efGroupTypes");

            entity.Property(e => e.EfGroupTypeId).HasColumnName("ef_group_type_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.GroupTypeName)
                .HasMaxLength(100)
                .HasColumnName("group_type_name");
        });

        modelBuilder.Entity<EfOu>(entity =>
        {
            entity.ToTable("efOUs");

            entity.Property(e => e.EfOuId).HasColumnName("ef_ou_id");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.OuName).HasColumnName("ou_name");
            entity.Property(e => e.Type)
                .HasMaxLength(5)
                .IsFixedLength()
                .HasColumnName("type");
        });

        modelBuilder.Entity<EfOuassignedRole>(entity =>
        {
            entity.ToTable("efOUAssignedRoles");

            entity.Property(e => e.EfOuAssignedRoleId).HasColumnName("ef_ou_assigned_role_id");
            entity.Property(e => e.EfOuId).HasColumnName("ef_ou_id");
            entity.Property(e => e.EfRoleId).HasColumnName("ef_role_id");
        });

        modelBuilder.Entity<EfPassword>(entity =>
        {
            entity.ToTable("efPasswords");

            entity.Property(e => e.EfPasswordId).HasColumnName("ef_password_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.Disabled).HasColumnName("disabled");
            entity.Property(e => e.EfUserId).HasColumnName("ef_user_id");
            entity.Property(e => e.PasswordSecret).HasColumnName("password_secret");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");

            entity.HasOne(d => d.EfUser).WithMany(p => p.EfPasswords)
                .HasForeignKey(d => d.EfUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efPasswords_Users");
        });

        modelBuilder.Entity<EfPermission>(entity =>
        {
            entity.ToTable("efPermissions");

            entity.Property(e => e.EfPermissionId).HasColumnName("ef_permission_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .HasColumnName("display_name");
            entity.Property(e => e.PermissionName)
                .HasMaxLength(100)
                .HasColumnName("permission_name");
            entity.Property(e => e.TableName)
                .HasMaxLength(100)
                .HasColumnName("table_name");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
        });

        modelBuilder.Entity<EfRole>(entity =>
        {
            entity.ToTable("efRoles");

            entity.Property(e => e.EfRoleId).HasColumnName("ef_role_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.DeletedAt).HasColumnName("deleted_at");
            entity.Property(e => e.Description).HasColumnName("description");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(100)
                .HasColumnName("display_name");
            entity.Property(e => e.RoleName)
                .HasMaxLength(100)
                .HasColumnName("role_name");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
        });

        modelBuilder.Entity<EfRoleAssignedPermission>(entity =>
        {
            entity.ToTable("efRoleAssignedPermissions");

            entity.Property(e => e.EfRoleAssignedPermissionId).HasColumnName("ef_role_assigned_permission_id");
            entity.Property(e => e.EfPermissionId).HasColumnName("ef_permission_id");
            entity.Property(e => e.EfRoleId).HasColumnName("ef_role_id");

            entity.HasOne(d => d.EfPermission).WithMany(p => p.EfRoleAssignedPermissions)
                .HasForeignKey(d => d.EfPermissionId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efRoleAssignedPermissions_efPermissions");

            entity.HasOne(d => d.EfRole).WithMany(p => p.EfRoleAssignedPermissions)
                .HasForeignKey(d => d.EfRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efRoleAssignedPermissions_efRoles");
        });

        modelBuilder.Entity<EfSetting>(entity =>
        {
            entity.ToTable("efSettings");

            entity.Property(e => e.EfSettingId).HasColumnName("ef_setting_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_efSettings_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.DisplayName)
                .HasMaxLength(50)
                .HasColumnName("display_name");
            entity.Property(e => e.SettingName)
                .HasMaxLength(50)
                .HasColumnName("setting_name");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.Value).HasColumnName("value");
        });

        modelBuilder.Entity<EfUser>(entity =>
        {
            entity.ToTable("efUsers");

            entity.Property(e => e.EfUserId).HasColumnName("ef_user_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Email)
                .HasMaxLength(100)
                .IsUnicode(false)
                .HasColumnName("email");
            entity.Property(e => e.EmailNotifications).HasColumnName("email_notifications");
            entity.Property(e => e.Emplid)
                .HasMaxLength(8)
                .IsUnicode(false)
                .IsFixedLength()
                .HasColumnName("emplid");
            entity.Property(e => e.Firstname)
                .HasMaxLength(100)
                .HasColumnName("firstname");
            entity.Property(e => e.IsDisabled).HasColumnName("is_disabled");
            entity.Property(e => e.Lastname)
                .HasMaxLength(100)
                .HasColumnName("lastname");
            entity.Property(e => e.Thumbnail)
                .IsUnicode(false)
                .HasColumnName("thumbnail");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");
            entity.Property(e => e.UserTypeId).HasColumnName("user_type_id");
            entity.Property(e => e.Username)
                .HasMaxLength(100)
                .HasColumnName("username");
        });

        modelBuilder.Entity<EfUserAssignedCellCarrier>(entity =>
        {
            entity.ToTable("efUserAssignedCellCarriers");

            entity.Property(e => e.EfUserAssignedCellCarrierId).HasColumnName("ef_user_assigned_cell_carrier_id");
            entity.Property(e => e.Active).HasColumnName("active");
            entity.Property(e => e.Cellphone)
                .HasMaxLength(15)
                .HasColumnName("cellphone");
            entity.Property(e => e.EfCellCarrierId).HasColumnName("ef_cell_carrier_id");
            entity.Property(e => e.EfUserId).HasColumnName("ef_user_id");

            entity.HasOne(d => d.EfCellCarrier).WithMany(p => p.EfUserAssignedCellCarriers)
                .HasForeignKey(d => d.EfCellCarrierId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efUserAssignedCellCarriers_CellCarriers1");

            entity.HasOne(d => d.EfUser).WithMany(p => p.EfUserAssignedCellCarriers)
                .HasForeignKey(d => d.EfUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efUserAssignedCellCarriers_Users");
        });

        modelBuilder.Entity<EfUserAssignedGroup>(entity =>
        {
            entity.ToTable("efUserAssignedGroups");

            entity.Property(e => e.EfUserAssignedGroupId).HasColumnName("ef_user_assigned_group_id");
            entity.Property(e => e.EfGroupId).HasColumnName("ef_group_id");
            entity.Property(e => e.EfUserId).HasColumnName("ef_user_id");

            entity.HasOne(d => d.EfGroup).WithMany(p => p.EfUserAssignedGroups)
                .HasForeignKey(d => d.EfGroupId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efUserAssignedGroups_Groups");

            entity.HasOne(d => d.EfUser).WithMany(p => p.EfUserAssignedGroups)
                .HasForeignKey(d => d.EfUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efUserAssignedGroups_Users");
        });

        modelBuilder.Entity<EfUserAssignedRole>(entity =>
        {
            entity.ToTable("efUserAssignedRoles");

            entity.Property(e => e.EfUserAssignedRoleId).HasColumnName("ef_user_assigned_role_id");
            entity.Property(e => e.EfRoleId).HasColumnName("ef_role_id");
            entity.Property(e => e.EfUserId).HasColumnName("ef_user_id");

            entity.HasOne(d => d.EfRole).WithMany(p => p.EfUserAssignedRoles)
                .HasForeignKey(d => d.EfRoleId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efUserAssignedRoles");

            entity.HasOne(d => d.EfUser).WithMany(p => p.EfUserAssignedRoles)
                .HasForeignKey(d => d.EfUserId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_efUserAssignedRoles_efUsers");
        });

        modelBuilder.Entity<EfUserLog>(entity =>
        {
            entity.HasKey(e => e.EfUserLogId).HasName("PK_UserLogs");

            entity.ToTable("efUserLogs");

            entity.Property(e => e.EfUserLogId).HasColumnName("ef_user_log_id");
            entity.Property(e => e.Action)
                .HasMaxLength(50)
                .HasColumnName("action");
            entity.Property(e => e.ClientIp).HasColumnName("client_ip");
            entity.Property(e => e.Controller)
                .HasMaxLength(50)
                .HasColumnName("controller");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.Message).HasColumnName("message");
            entity.Property(e => e.UrlCurrent).HasColumnName("url_current");
            entity.Property(e => e.UrlReferral).HasColumnName("url_referral");
            entity.Property(e => e.UserAgent).HasColumnName("user_agent");
        });

        modelBuilder.Entity<EfUserOu>(entity =>
        {
            entity.HasKey(e => e.EfUserOuId).HasName("PK_UserOUs");

            entity.ToTable("efUserOUs");

            entity.Property(e => e.EfUserOuId).HasColumnName("ef_user_ou_id");
            entity.Property(e => e.CreatedAt).HasColumnName("created_at");
            entity.Property(e => e.EfUserId).HasColumnName("ef_user_id");
            entity.Property(e => e.OuName).HasColumnName("ou_name");
        });

        modelBuilder.Entity<InvioceStatusType>(entity =>
        {
            entity.HasKey(e => e.InvoiceStatusTypeId);

            entity.Property(e => e.InvoiceStatusTypeId).HasColumnName("invoice_status_type_id");
            entity.Property(e => e.InvoiceStatusName)
                .HasMaxLength(100)
                .HasColumnName("invoice_status_name");
        });

        modelBuilder.Entity<Invoice>(entity =>
        {
            entity.Property(e => e.InvoiceId).HasColumnName("invoice_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_Invoices_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.InvoiceAmount)
                .HasColumnType("money")
                .HasColumnName("invoice_amount");
            entity.Property(e => e.InvoiceNumber)
                .HasMaxLength(10)
                .IsFixedLength()
                .HasColumnName("invoice_number");
            entity.Property(e => e.InvoiceStatusTypeId).HasColumnName("invoice_status_type_id");
            entity.Property(e => e.InvoiceTypeId).HasColumnName("invoice_type_id");
            entity.Property(e => e.JobOrderId).HasColumnName("job_order_id");
            entity.Property(e => e.LineHId).HasColumnName("line_h_id");
            entity.Property(e => e.RemovedAt).HasColumnName("removed_at");
            entity.Property(e => e.RemovedBy).HasColumnName("removed_by");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");

            entity.HasOne(d => d.InvoiceStatusType).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.InvoiceStatusTypeId)
                .HasConstraintName("FK_Invoices_InvoiceStatusTypes");

            entity.HasOne(d => d.InvoiceType).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.InvoiceTypeId)
                .HasConstraintName("FK_Invoices_InvoiceTypes");

            entity.HasOne(d => d.JobOrder).WithMany(p => p.Invoices)
                .HasForeignKey(d => d.JobOrderId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_Invoices_JobOrders");
        });

        modelBuilder.Entity<InvoiceStatusType>(entity =>
        {
            entity.Property(e => e.InvoiceStatusTypeId).HasColumnName("invoice_status_type_id");
            entity.Property(e => e.InvoiceStatusTypeName)
                .HasMaxLength(100)
                .HasColumnName("invoice_status_type_name");
        });

        modelBuilder.Entity<InvoiceType>(entity =>
        {
            entity.Property(e => e.InvoiceTypeId)
                .ValueGeneratedNever()
                .HasColumnName("invoice_type_id");
            entity.Property(e => e.InvoiceTypeName)
                .HasMaxLength(50)
                .HasColumnName("invoice_type_name");
        });

        modelBuilder.Entity<JobOrder>(entity =>
        {
            entity.Property(e => e.JobOrderId).HasColumnName("job_order_id");
            entity.Property(e => e.ContractId).HasColumnName("contract_id");
            entity.Property(e => e.CreatedAt)
                .HasDefaultValueSql("(getdate())", "DF_JobOrders_created_at")
                .HasColumnName("created_at");
            entity.Property(e => e.CreatedBy).HasColumnName("created_by");
            entity.Property(e => e.JobOrderNumber)
                .HasMaxLength(100)
                .HasColumnName("job_order_number");
            entity.Property(e => e.JobOrderStatusTypeId).HasColumnName("job_order_status_type_id");
            entity.Property(e => e.JobOrderTotalValue)
                .HasColumnType("money")
                .HasColumnName("job_order_total_value");
            entity.Property(e => e.RemovedAt).HasColumnName("removed_at");
            entity.Property(e => e.RemovedBy).HasColumnName("removed_by");
            entity.Property(e => e.UpdatedAt).HasColumnName("updated_at");
            entity.Property(e => e.UpdatedBy).HasColumnName("updated_by");

            entity.HasOne(d => d.Contract).WithMany(p => p.JobOrders)
                .HasForeignKey(d => d.ContractId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_JobOrders_Contracts");

            entity.HasOne(d => d.JobOrderStatusType).WithMany(p => p.JobOrders)
                .HasForeignKey(d => d.JobOrderStatusTypeId)
                .HasConstraintName("FK_JobOrders_JobOrderStatusTypes");
        });

        modelBuilder.Entity<JobOrderStatusType>(entity =>
        {
            entity.Property(e => e.JobOrderStatusTypeId).HasColumnName("job_order_status_type_id");
            entity.Property(e => e.JobOrderStatusTypeName)
                .HasMaxLength(100)
                .HasColumnName("job_order_status_type_name");
        });

        modelBuilder.Entity<Plant>(entity =>
        {
            entity.Property(e => e.PlantId).HasColumnName("plant_id");
            entity.Property(e => e.Address).HasColumnName("address");
            entity.Property(e => e.Heading).HasColumnName("heading");
            entity.Property(e => e.Height).HasColumnName("height");
            entity.Property(e => e.HopperSize).HasColumnName("hopper_size");
            entity.Property(e => e.IsDeleted).HasColumnName("is_deleted");
            entity.Property(e => e.IsDewatering).HasColumnName("is_dewatering");
            entity.Property(e => e.Latitude).HasColumnName("latitude");
            entity.Property(e => e.Longitude).HasColumnName("longitude");
            entity.Property(e => e.Pitch).HasColumnName("pitch");
            entity.Property(e => e.PlantName).HasColumnName("plant_name");
            entity.Property(e => e.PlantNumber).HasColumnName("plant_number");
            entity.Property(e => e.Roll).HasColumnName("roll");
        });

        modelBuilder.Entity<PlantArea>(entity =>
        {
            entity.Property(e => e.PlantAreaId).HasColumnName("plant_area_id");
            entity.Property(e => e.PlantAreaName).HasColumnName("plant_area_name");
            entity.Property(e => e.PlantId).HasColumnName("plant_id");

            entity.HasOne(d => d.Plant).WithMany(p => p.PlantAreas)
                .HasForeignKey(d => d.PlantId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_PlantAreas_Plants");
        });

        modelBuilder.Entity<WorkItem>(entity =>
        {
            entity.HasKey(e => e.WorkItemId).HasName("PK_work_items");

            entity.Property(e => e.WorkItemId).HasColumnName("work_item_id");
            entity.Property(e => e.ChangedAt).HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by");
            entity.Property(e => e.CurrentItem).HasColumnName("current_item");
            entity.Property(e => e.Name)
                .IsUnicode(false)
                .HasColumnName("name");
            entity.Property(e => e.PreviousItem).HasColumnName("previous_item");
            entity.Property(e => e.WorkflowId).HasColumnName("workflow_id");

            entity.HasOne(d => d.Workflow).WithMany(p => p.WorkItems)
                .HasForeignKey(d => d.WorkflowId)
                .OnDelete(DeleteBehavior.ClientSetNull)
                .HasConstraintName("FK_WorkItems_Workflows");
        });

        modelBuilder.Entity<Workflow>(entity =>
        {
            entity.Property(e => e.WorkflowId).HasColumnName("workflow_id");
            entity.Property(e => e.ChangedAt).HasColumnName("changed_at");
            entity.Property(e => e.ChangedBy).HasColumnName("changed_by");
            entity.Property(e => e.Detail)
                .IsUnicode(false)
                .HasColumnName("detail");
            entity.Property(e => e.Name)
                .IsUnicode(false)
                .HasColumnName("name");
        });

        OnModelCreatingPartial(modelBuilder);
    }

    partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
}
