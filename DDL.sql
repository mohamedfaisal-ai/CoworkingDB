if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('RESERVATION') and o.name = 'FK_RESERVAT_BOOKED_WORKSPAC')
alter table RESERVATION
   drop constraint FK_RESERVAT_BOOKED_WORKSPAC
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('RESERVATION') and o.name = 'FK_RESERVAT_MAKES_MEMBERS')
alter table RESERVATION
   drop constraint FK_RESERVAT_MAKES_MEMBERS
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('RESERVED_EQUIPMENT') and o.name = 'FK_RESERVED_INCLUDE_EQUIPMEN')
alter table RESERVED_EQUIPMENT
   drop constraint FK_RESERVED_INCLUDE_EQUIPMEN
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('RESERVED_EQUIPMENT') and o.name = 'FK_RESERVED_INCLUDE2_RESERVAT')
alter table RESERVED_EQUIPMENT
   drop constraint FK_RESERVED_INCLUDE2_RESERVAT
go

if exists (select 1
   from sys.sysreferences r join sys.sysobjects o on (o.id = r.constid and o.type = 'F')
   where r.fkeyid = object_id('WORKSPACE') and o.name = 'FK_WORKSPAC_CONTAINS_URBAN_HU')
alter table WORKSPACE
   drop constraint FK_WORKSPAC_CONTAINS_URBAN_HU
go

if exists (select 1
            from  sysobjects
           where  id = object_id('EQUIPMENT')
            and   type = 'U')
   drop table EQUIPMENT
go

if exists (select 1
            from  sysobjects
           where  id = object_id('MEMBERS')
            and   type = 'U')
   drop table MEMBERS
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('RESERVATION')
            and   name  = 'MAKES_FK'
            and   indid > 0
            and   indid < 255)
   drop index RESERVATION.MAKES_FK
go

if exists (select 1
            from  sysobjects
           where  id = object_id('RESERVATION')
            and   type = 'U')
   drop table RESERVATION
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('RESERVED_EQUIPMENT')
            and   name  = 'INCLUDE_FK'
            and   indid > 0
            and   indid < 255)
   drop index RESERVED_EQUIPMENT.INCLUDE_FK
go

if exists (select 1
            from  sysobjects
           where  id = object_id('RESERVED_EQUIPMENT')
            and   type = 'U')
   drop table RESERVED_EQUIPMENT
go

if exists (select 1
            from  sysobjects
           where  id = object_id('URBAN_HUB')
            and   type = 'U')
   drop table URBAN_HUB
go

if exists (select 1
            from  sysindexes
           where  id    = object_id('WORKSPACE')
            and   name  = 'CONTAINS_FK'
            and   indid > 0
            and   indid < 255)
   drop index WORKSPACE.CONTAINS_FK
go

if exists (select 1
            from  sysobjects
           where  id = object_id('WORKSPACE')
            and   type = 'U')
   drop table WORKSPACE
go

/*==============================================================*/
/* Table: EQUIPMENT                                             */
/*==============================================================*/
create table EQUIPMENT (
   EQUIPMENTID          int                  not null,
   EQUIPMENTNAME        varchar(20)          null,
   EQUIPMENTTYPE        varchar(20)          null,
   constraint PK_EQUIPMENT primary key (EQUIPMENTID)
)
go

/*==============================================================*/
/* Table: MEMBERS                                               */
/*==============================================================*/
create table MEMBERS (
   MEMBERID_            int                  not null,
   FULLNAME             varchar(50)          null,
   CORPORATEAFFILIATION varchar(50)          null,
   DIGITALID            varchar(20)          null,
   constraint PK_MEMBERS primary key (MEMBERID_)
)
go

/*==============================================================*/
/* Table: RESERVATION                                           */
/*==============================================================*/
create table RESERVATION (
   WORKSPACEID_         int                  null,
   MEMBERID_            int                  null,
   RESERVATIONID        int                  not null,
   RESERVATIONDATE      datetime             null,
   STARTTIME            datetime             null,
   ENDTIME              datetime             null,
   TOTALHOURS           int                  null,
   STATUS               varchar(10)          null,
   constraint PK_RESERVATION primary key (RESERVATIONID)
)
go

/*==============================================================*/
/* Index: MAKES_FK                                              */
/*==============================================================*/
create index MAKES_FK on RESERVATION (
MEMBERID_ ASC
)
go

/*==============================================================*/
/* Table: RESERVED_EQUIPMENT                                    */
/*==============================================================*/
create table RESERVED_EQUIPMENT (
   EQUIPMENTID          int                  null,
   RESERVATIONID        int                  null,
   DURATIONOFUSER       int                  null
)
go

/*==============================================================*/
/* Index: INCLUDE_FK                                            */
/*==============================================================*/
create index INCLUDE_FK on RESERVED_EQUIPMENT (
EQUIPMENTID ASC
)
go

/*==============================================================*/
/* Table: URBAN_HUB                                             */
/*==============================================================*/
create table URBAN_HUB (
   HUBID                int                  not null,
   HUBNAME              varchar(200)         null,
   DISTRICT             varchar(200)         null,
   ARCHITECTURALLAYOUT  varchar(200)         null,
   constraint PK_URBAN_HUB primary key (HUBID)
)
go

/*==============================================================*/
/* Table: WORKSPACE                                             */
/*==============================================================*/
create table WORKSPACE (
   HUBID                int                  null,
   WORKSPACEID_         int                  not null,
   WORKSPACETYPE        varchar(20)          null,
   HOURLYRATE           decimal              null,
   DAILYRATE            decimal              null,
   AVAILABILITYSTATUS   bit                  null,
   constraint PK_WORKSPACE primary key (WORKSPACEID_)
)
go

/*==============================================================*/
/* Index: CONTAINS_FK                                           */
/*==============================================================*/
create index CONTAINS_FK on WORKSPACE (
HUBID ASC
)
go

alter table RESERVATION
   add constraint FK_RESERVAT_BOOKED_WORKSPAC foreign key (WORKSPACEID_)
      references WORKSPACE (WORKSPACEID_)
go

alter table RESERVATION
   add constraint FK_RESERVAT_MAKES_MEMBERS foreign key (MEMBERID_)
      references MEMBERS (MEMBERID_)
go

alter table RESERVED_EQUIPMENT
   add constraint FK_RESERVED_INCLUDE_EQUIPMEN foreign key (EQUIPMENTID)
      references EQUIPMENT (EQUIPMENTID)
go

alter table RESERVED_EQUIPMENT
   add constraint FK_RESERVED_INCLUDE2_RESERVAT foreign key (RESERVATIONID)
      references RESERVATION (RESERVATIONID)
go

alter table WORKSPACE
   add constraint FK_WORKSPAC_CONTAINS_URBAN_HU foreign key (HUBID)
      references URBAN_HUB (HUBID)
go