use master
go

create database GorselProg2025
go

use GorselProg2025
go

create table Users(
	Id int identity primary key,
	Username nvarchar(max),
	pass nvarchar(max)
)