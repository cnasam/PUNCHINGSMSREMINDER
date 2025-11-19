using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;


namespace Punching.DataClass
{
    public partial class ModelContext : DbContext
    {
        public ModelContext()
        {
        }

        public ModelContext(DbContextOptions<ModelContext> options)
            : base(options)
        {
        }

        public virtual DbSet<DailyAttend> DailyAttends { get; set; } = null!;
        public virtual DbSet<TimeTab> TimeTabs { get; set; } = null!;
        public virtual DbSet<EmployFirm> EmployFirms { get; set; } = null!;
        public virtual DbSet<EmployPersonalDtl> EmployPersonalDtls { get; set; } = null!;

        public virtual DbSet<EmployeeMaster> EmployeeMasters { get; set; } = null!;

        public virtual DbSet<Dual> Duals { get; set; } = null!;

        public virtual DbSet<HrmTourDtl> HrmTourDtls { get; set; } = null!;
        public virtual DbSet<PunchingAlert> PunchingAlerts { get; set; } = null!;



        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            if (!optionsBuilder.IsConfigured)
            {
#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
                //optionsBuilder.UseOracle("User Id=mactech;Password=tech#1234;Data Source=10.192.5.15:1521/macuat", options => options.UseOracleSQLCompatibility("11"));
                optionsBuilder.UseOracle("User Id=mactech;Password=cam#1234;Data Source=10.192.2.11:1521/comdb", options => options.UseOracleSQLCompatibility("11"));

            }
        }


        //        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        //        {
        //            if (!optionsBuilder.IsConfigured)
        //            {
        //#warning To protect potentially sensitive information in your connection string, you should move it out of source code. You can avoid scaffolding the connection string by using the Name= syntax to read it from configuration - see https://go.microsoft.com/fwlink/?linkid=2131148. For more guidance on storing connection strings, see http://go.microsoft.com/fwlink/?LinkId=723263.
        //                optionsBuilder.UseOracle("User Id=mactech;Password=cam#1234;Data Source=10.192.2.11:1521/comdb",options=>options.UseOracleSQLCompatibility("11"));
        //            }
        //        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("MACTECH")
               .UseCollation("USING_NLS_COMP");




            modelBuilder.Entity<HrmTourDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("HRM_TOUR_DTL");

                entity.HasIndex(e => new { e.EmpCode, e.FromDt, e.ToDt, e.BranchId, e.PostId, e.DepId, e.TourId }, "TOUR1");

                entity.HasIndex(e => new { e.EmpCode, e.FromDt, e.ToDt, e.TourId }, "TOUR2");

                entity.Property(e => e.AdvanceRs)
                    .HasColumnType("NUMBER(15,2)")
                    .HasColumnName("ADVANCE_RS");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.DepId)
                    .HasPrecision(5)
                    .HasColumnName("DEP_ID");

                entity.Property(e => e.DesigId)
                    .HasPrecision(3)
                    .HasColumnName("DESIG_ID");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(6)
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.FromDt)
                    .HasColumnType("DATE")
                    .HasColumnName("FROM_DT");

                entity.Property(e => e.FromTime)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("FROM_TIME");

                entity.Property(e => e.Others)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("OTHERS");

                entity.Property(e => e.PostId)
                    .HasPrecision(4)
                    .HasColumnName("POST_ID");

                entity.Property(e => e.RecomDt)
                    .HasColumnType("DATE")
                    .HasColumnName("RECOM_DT");

                entity.Property(e => e.RecomPerson)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("RECOM_PERSON");

                entity.Property(e => e.RejectDt)
                    .HasColumnType("DATE")
                    .HasColumnName("REJECT_DT");

                entity.Property(e => e.RejectReason)
                    .HasMaxLength(200)
                    .IsUnicode(false)
                    .HasColumnName("REJECT_REASON");

                entity.Property(e => e.SanctionDt)
                    .HasColumnType("DATE")
                    .HasColumnName("SANCTION_DT");

                entity.Property(e => e.SanctionPerson)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("SANCTION_PERSON");

                entity.Property(e => e.SrNumber)
                    .HasPrecision(9)
                    .HasColumnName("SR_NUMBER");

                entity.Property(e => e.ToBranch)
                    .HasPrecision(4)
                    .HasColumnName("TO_BRANCH");

                entity.Property(e => e.ToDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TO_DT");

                entity.Property(e => e.ToTime)
                    .HasMaxLength(11)
                    .IsUnicode(false)
                    .HasColumnName("TO_TIME");

                entity.Property(e => e.TourId)
                    .HasPrecision(2)
                    .HasColumnName("TOUR_ID");

                entity.Property(e => e.TourPurpose)
                    .HasMaxLength(150)
                    .IsUnicode(false)
                    .HasColumnName("TOUR_PURPOSE");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");

                entity.Property(e => e.TrainingNormal)
                    .HasPrecision(1)
                    .HasColumnName("TRAINING_NORMAL");
            });

            modelBuilder.Entity<PunchingAlert>(entity =>
            {
                entity.HasKey(e=>e.Empcode);

                entity.ToTable("PUNCHING_ALERT");

                entity.Property(e => e.Count)
                    .HasPrecision(3)
                    .HasColumnName("COUNT");

                entity.Property(e => e.Empcode)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("EMPCODE");

                entity.Property(e => e.TraDt)
                    .HasColumnType("DATE")
                    .HasColumnName("TRA_DT");
            });







            modelBuilder.Entity<DailyAttend>(entity =>
            {
                entity.HasKey(e => new { e.EmpCode, e.CurrDate })
                    .HasName("P_DAILY_ATTEND");

                entity.ToTable("DAILY_ATTEND");

                entity.HasIndex(e => new { e.EmpCode, e.BranchId }, "IDX$$_0001001E");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(7)
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.CurrDate)
                    .HasColumnType("DATE")
                    .HasColumnName("CURR_DATE");

                entity.Property(e => e.Block)
                    .HasMaxLength(70)
                    .IsUnicode(false)
                    .HasColumnName("BLOCK");

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.Category)
                    .HasPrecision(3)
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.EBranch)
                    .HasPrecision(4)
                    .HasColumnName("E_BRANCH");

                entity.Property(e => e.EPhoto)
                    .HasColumnType("BLOB")
                    .HasColumnName("E_PHOTO");

                entity.Property(e => e.EShift)
                    .HasPrecision(3)
                    .HasColumnName("E_SHIFT");

                entity.Property(e => e.ETime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("E_TIME");

                entity.Property(e => e.EcTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("EC_TIME");

                entity.Property(e => e.FirmId)
                    .HasPrecision(3)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.GunStatus)
                    .HasPrecision(3)
                    .HasColumnName("GUN_STATUS");

                entity.Property(e => e.MBranch)
                    .HasPrecision(4)
                    .HasColumnName("M_BRANCH");

                entity.Property(e => e.MPhoto)
                    .HasColumnType("BLOB")
                    .HasColumnName("M_PHOTO");

                entity.Property(e => e.MShift)
                    .HasPrecision(3)
                    .HasColumnName("M_SHIFT");

                entity.Property(e => e.MTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("M_TIME");

                entity.Property(e => e.McTime)
                    .HasMaxLength(8)
                    .IsUnicode(false)
                    .HasColumnName("MC_TIME");

                entity.Property(e => e.PayId)
                    .HasPrecision(3)
                    .HasColumnName("PAY_ID");

                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("SHIFT_ID");

                entity.Property(e => e.StatusId)
                    .HasPrecision(3)
                    .HasColumnName("STATUS_ID");
            });


            modelBuilder.Entity<Dual>(entity =>
            {
                entity.HasKey(e => e.SysDate);
                //await _dbContext.Dual.FromSqlRaw("Select sysdate from dual;").ToListAsync();
            });

            modelBuilder.Entity<EmployPersonalDtl>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("EMPLOY_PERSONAL_DTL");

                entity.HasIndex(e => new { e.EmpCode, e.PermPin, e.PresPin }, "EMP_PERSONALDTL2");

                entity.Property(e => e.BirthDate)
                    .HasColumnType("DATE")
                    .HasColumnName("BIRTH_DATE");

                entity.Property(e => e.BloodId)
                    .HasPrecision(2)
                    .HasColumnName("BLOOD_ID");

                entity.Property(e => e.Caste)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("CASTE");

                entity.Property(e => e.ChildNumber)
                    .HasPrecision(2)
                    .HasColumnName("CHILD_NUMBER");

                entity.Property(e => e.ContPhone)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("CONT_PHONE");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(8)
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.EmpEmail)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("EMP_EMAIL");

                entity.Property(e => e.EmpName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("EMP_NAME");

                entity.Property(e => e.FatherName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("FATHER_NAME");

                entity.Property(e => e.IdProof)
                    .HasPrecision(2)
                    .HasColumnName("ID_PROOF");

                entity.Property(e => e.IdproofNumber)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("IDPROOF_NUMBER");

                entity.Property(e => e.Landmark)
                    .HasMaxLength(60)
                    .IsUnicode(false)
                    .HasColumnName("LANDMARK");

                entity.Property(e => e.MaritalStatus)
                    .HasPrecision(2)
                    .HasColumnName("MARITAL_STATUS");

                entity.Property(e => e.NearestBranch)
                    .HasPrecision(5)
                    .HasColumnName("NEAREST_BRANCH");

                entity.Property(e => e.PermAdd1)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PERM_ADD1");

                entity.Property(e => e.PermPin)
                    .HasPrecision(8)
                    .HasColumnName("PERM_PIN");

                entity.Property(e => e.Pp)
                    .HasMaxLength(5)
                    .IsUnicode(false)
                    .HasColumnName("PP");

                entity.Property(e => e.PresAdd1)
                    .HasMaxLength(50)
                    .IsUnicode(false)
                    .HasColumnName("PRES_ADD1");

                entity.Property(e => e.PresPin)
                    .HasPrecision(8)
                    .HasColumnName("PRES_PIN");

                entity.Property(e => e.ReligionId)
                    .HasPrecision(2)
                    .HasColumnName("RELIGION_ID");

                entity.Property(e => e.Remarks)
                    .HasMaxLength(500)
                    .IsUnicode(false)
                    .HasColumnName("REMARKS");

                entity.Property(e => e.ResPhone)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("RES_PHONE");

                entity.Property(e => e.Sex)
                    .HasPrecision(2)
                    .HasColumnName("SEX");

                entity.Property(e => e.SpouseName)
                    .HasMaxLength(40)
                    .IsUnicode(false)
                    .HasColumnName("SPOUSE_NAME");

                entity.Property(e => e.SslcNo)
                    .HasMaxLength(20)
                    .IsUnicode(false)
                    .HasColumnName("SSLC_NO");

                entity.Property(e => e.SslcState)
                    .HasMaxLength(25)
                    .IsUnicode(false)
                    .HasColumnName("SSLC_STATE");

                entity.Property(e => e.SslcYr)
                    .HasMaxLength(4)
                    .IsUnicode(false)
                    .HasColumnName("SSLC_YR");

                entity.Property(e => e.Status)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("STATUS")
                    .IsFixedLength();

                entity.Property(e => e.VerifiedBy)
                    .HasPrecision(5)
                    .HasColumnName("VERIFIED_BY");

                entity.Property(e => e.VerifiedDt)
                    .HasColumnType("DATE")
                    .HasColumnName("VERIFIED_DT");
            });





            modelBuilder.Entity<EmployFirm>(entity =>
            {
                entity.HasKey(e => e.EmpCode)
                    .HasName("EMP_PRM");

                entity.ToTable("EMPLOY_FIRM");

                entity.HasIndex(e => new { e.EmpCode, e.FirmId }, "EMP_FIRM_KEY")
                    .IsUnique();

                entity.HasIndex(e => new { e.FirmId, e.EmpCode }, "IDX$$_2D9F0006");

                entity.HasIndex(e => e.FirmId, "I_EMP_FIRM_4");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(7)
                    .ValueGeneratedNever()
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.BranchId)
                    .HasPrecision(5)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.FirmId)
                    .HasPrecision(7)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.FromDt)
                    .HasColumnType("DATE")
                    .HasColumnName("FROM_DT");
            });

            modelBuilder.Entity<TimeTab>(entity =>
            {
                entity.HasNoKey();

                entity.ToTable("TIME_TAB");

                entity.HasIndex(e => e.ShiftId, "TIMETAB1");

                entity.HasIndex(e => new { e.ShiftId, e.InTime, e.OutTime }, "TIMETAB2");

                entity.Property(e => e.EarlyTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("EARLY_TIME");

                entity.Property(e => e.InTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("IN_TIME");

                entity.Property(e => e.LmtTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("LMT_TIME");

                entity.Property(e => e.McryTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("MCRY_TIME");

                entity.Property(e => e.NcryTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("NCRY_TIME");

                entity.Property(e => e.OutTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("OUT_TIME");

                entity.Property(e => e.OvrTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("OVR_TIME");

                entity.Property(e => e.Shift)
                    .HasMaxLength(15)
                    .IsUnicode(false)
                    .HasColumnName("SHIFT");

                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("SHIFT_ID");

                entity.Property(e => e.StartTime)
                    .HasMaxLength(10)
                    .IsUnicode(false)
                    .HasColumnName("START_TIME");
            });




            modelBuilder.Entity<EmployeeMaster>(entity =>
            {
                entity.HasKey(e => e.EmpCode)
                    .HasName("P_EMPLOYEE_MASTER");

                entity.ToTable("EMPLOYEE_MASTER");

                entity.HasIndex(e => new { e.StatusId, e.EmpCode }, "IDX$$_00010041");

                entity.HasIndex(e => new { e.EmpCode, e.StatusId }, "IDX$$_00010047");

                entity.HasIndex(e => new { e.EmpCode, e.FirmId, e.DepartmentId, e.DesignationId, e.PostId }, "I_EMPLOYEE_MASTER1");

                entity.HasIndex(e => e.BranchId, "I_EMPLOYEE_MASTER_10");

                entity.HasIndex(e => e.DesignationId, "I_EMPLOYEE_MASTER_5");

                entity.HasIndex(e => e.DepartmentId, "I_EMPLOYEE_MASTER_7");

                entity.HasIndex(e => e.StatusId, "I_EMPLOYEE_MASTER_9");

                entity.Property(e => e.EmpCode)
                    .HasPrecision(10)
                    .ValueGeneratedNever()
                    .HasColumnName("EMP_CODE");

                entity.Property(e => e.AccessId)
                    .HasPrecision(4)
                    .HasColumnName("ACCESS_ID");

                entity.Property(e => e.BasicDt)
                    .HasColumnType("DATE")
                    .HasColumnName("BASIC_DT");

                entity.Property(e => e.BasicPay)
                    .HasColumnType("NUMBER(9,2)")
                    .HasColumnName("BASIC_PAY");

                entity.Property(e => e.BlockId)
                    .HasPrecision(3)
                    .HasColumnName("BLOCK_ID");

                entity.Property(e => e.BondFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("BOND_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.BranchId)
                    .HasPrecision(4)
                    .HasColumnName("BRANCH_ID");

                entity.Property(e => e.Category)
                    .HasPrecision(3)
                    .HasColumnName("CATEGORY");

                entity.Property(e => e.DaFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("DA_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.DepartmentId)
                    .HasPrecision(4)
                    .HasColumnName("DEPARTMENT_ID");

                entity.Property(e => e.DesignationId)
                    .HasPrecision(3)
                    .HasColumnName("DESIGNATION_ID");

                entity.Property(e => e.EmpName)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("EMP_NAME");

                entity.Property(e => e.EmpType)
                    .HasPrecision(1)
                    .HasColumnName("EMP_TYPE");

                entity.Property(e => e.EsiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("ESI_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.FirmId)
                    .HasPrecision(2)
                    .HasColumnName("FIRM_ID");

                entity.Property(e => e.GradeId)
                    .HasPrecision(2)
                    .HasColumnName("GRADE_ID");

                entity.Property(e => e.GratiFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("GRATI_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.JoinDt)
                    .HasColumnType("DATE")
                    .HasColumnName("JOIN_DT");

                entity.Property(e => e.MediclaimFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("MEDICLAIM_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.PaidAmt)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("PAID_AMT");

                entity.Property(e => e.Password)
                    .HasMaxLength(80)
                    .IsUnicode(false)
                    .HasColumnName("PASSWORD")
                    .HasDefaultValueSql("null\n");

                entity.Property(e => e.PfFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("PF_FLAG")
                    .IsFixedLength();

                entity.Property(e => e.PostId)
                    .HasPrecision(4)
                    .HasColumnName("POST_ID");

                entity.Property(e => e.Rejoining)
                    .HasPrecision(1)
                    .HasColumnName("REJOINING");

                entity.Property(e => e.SecurityDep)
                    .HasColumnType("NUMBER(7,2)")
                    .HasColumnName("SECURITY_DEP");

                entity.Property(e => e.ShiftId)
                    .HasPrecision(3)
                    .HasColumnName("SHIFT_ID");

                entity.Property(e => e.StampPaper)
                    .HasPrecision(1)
                    .HasColumnName("STAMP_PAPER");

                entity.Property(e => e.StatusId)
                    .HasPrecision(2)
                    .HasColumnName("STATUS_ID");

                entity.Property(e => e.TaxFlag)
                    .HasMaxLength(1)
                    .IsUnicode(false)
                    .HasColumnName("TAX_FLAG")
                    .IsFixedLength();
            });


            modelBuilder.HasSequence("ACC_SEQ").IsCyclic();

            modelBuilder.HasSequence("CIRCULAR_SEQ").IsCyclic();

            modelBuilder.HasSequence("CLIENT_SEQ");

            modelBuilder.HasSequence("COLL_SEQ").IsCyclic();

            modelBuilder.HasSequence("CUST_CODE");

            modelBuilder.HasSequence("DEBALLOTNO_SEQ");

            modelBuilder.HasSequence("DOOSTEP_CUSTID");

            modelBuilder.HasSequence("DOOSTEP_REQID");

            modelBuilder.HasSequence("EMAIL_SEQ");

            modelBuilder.HasSequence("J_LEAVE");

            modelBuilder.HasSequence("MAFOUND_ACC_ENTRY_TEMP_ID");

            modelBuilder.HasSequence("MAFOUND_ACC_TRAN_UNIQUE_ID");

            modelBuilder.HasSequence("MAFOUND_API_EXCEPTION_ID");

            modelBuilder.HasSequence("MAFOUND_API_REQ_LOG_ID");

            modelBuilder.HasSequence("MAFOUND_API_USER_ID");

            modelBuilder.HasSequence("MAIL_CALENDAR_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQ_TEMP").IsCyclic();

            modelBuilder.HasSequence("MAIL_SEQUENCE").IsCyclic();

            modelBuilder.HasSequence("MICROSOFTSEQDTPROPERTIES");

            modelBuilder.HasSequence("ONE_SEQ");

            modelBuilder.HasSequence("ORACLESEQCOUNT");

            modelBuilder.HasSequence("PLEDGE_SEQ").IsCyclic();

            modelBuilder.HasSequence("PLSQL_PROFILER_RUNNUMBER");

            modelBuilder.HasSequence("PRECLOSURESERIES");

            modelBuilder.HasSequence("QA_DEFFECT_IDS");

            modelBuilder.HasSequence("QA_MEDIAFILEID_SEQ");

            modelBuilder.HasSequence("REGISTER_SEQ");

            modelBuilder.HasSequence("RENT_MABEN");

            modelBuilder.HasSequence("RENT_TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("REP_SEQ").IsCyclic();

            modelBuilder.HasSequence("SECURITY_MEM").IsCyclic();

            modelBuilder.HasSequence("SEQ_ACC1");

            modelBuilder.HasSequence("SEQ_BAL1");

            modelBuilder.HasSequence("SEQ_BUG_LOG_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACK_ID");

            modelBuilder.HasSequence("SEQ_BUG_TRACKING");

            modelBuilder.HasSequence("SEQ_CASH_P");

            modelBuilder.HasSequence("SEQ_CASH1");

            modelBuilder.HasSequence("SEQ_CRB_APPID");

            modelBuilder.HasSequence("SEQ_CRB_ID");

            modelBuilder.HasSequence("SEQ_CRB_RECCOMID");

            modelBuilder.HasSequence("SEQ_D_A");

            modelBuilder.HasSequence("SEQ_DAILY_WORK_TRACK");

            modelBuilder.HasSequence("SEQ_DELAY_ID");

            modelBuilder.HasSequence("SEQ_FEEDBACK_ID");

            modelBuilder.HasSequence("SEQ_FUND");

            modelBuilder.HasSequence("SEQ_INSU_COM_ID");

            modelBuilder.HasSequence("SEQ_INV");

            modelBuilder.HasSequence("SEQ_IP_ID");

            modelBuilder.HasSequence("SEQ_ITEM_ID");

            modelBuilder.HasSequence("SEQ_ITPROJECT_ERRORID");

            modelBuilder.HasSequence("SEQ_NEW_FA");

            modelBuilder.HasSequence("SEQ_POLU_ID");

            modelBuilder.HasSequence("SEQ_PROJECT_ID");

            modelBuilder.HasSequence("SEQ_PWA_ID");

            modelBuilder.HasSequence("SEQ_REF1");

            modelBuilder.HasSequence("SEQ_RENT_AGREE");

            modelBuilder.HasSequence("SEQ_RSL_NPA_VIG_ID");

            modelBuilder.HasSequence("SEQ_SERVICE_DOC");

            modelBuilder.HasSequence("SEQ_SERVICE_ID");

            modelBuilder.HasSequence("SEQ_SUB_TASK");

            modelBuilder.HasSequence("SEQ_TAX").IsCyclic();

            modelBuilder.HasSequence("SEQ_TAX_NOTICE");

            modelBuilder.HasSequence("SEQ_TEMPID");

            modelBuilder.HasSequence("SEQ_TRACKER_ID");

            modelBuilder.HasSequence("SEQ_TRANSACTION_ID");

            modelBuilder.HasSequence("SEQ_TSK");

            modelBuilder.HasSequence("SEQ_UNIQ_ID");

            modelBuilder.HasSequence("SEQ_VIGILANCE");

            modelBuilder.HasSequence("SEQ_VIGILANCE_SR_NO");

            modelBuilder.HasSequence("SEQ_VIGILANCE_VISIT");

            modelBuilder.HasSequence("SEQ1").IsCyclic();

            modelBuilder.HasSequence("TDS_CERTIFICATE").IsCyclic();

            modelBuilder.HasSequence("TEMP_SEQ");

            modelBuilder.HasSequence("TESTSEQ");

            modelBuilder.HasSequence("TRUSTEESERIES");

            modelBuilder.HasSequence("VAPT_ASSIGNED_ID_SEQ");

            modelBuilder.HasSequence("VAPT_ISSUE_ID_SEQ");

            OnModelCreatingPartial(modelBuilder);
        }

        partial void OnModelCreatingPartial(ModelBuilder modelBuilder);
    }
}
