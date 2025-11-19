create database	cabinet
create table Medecin (NumeroM int primary key,nomM varchar(50),prenomM varchar(50),passs int , tel int)
create table Secretaire(NumeroS int primary key , nomS varchar(50),prenomS varchar(50),passs int , tel int,DateDebut datetime)
create table RendezVous(IdRdv int primary key,Daterdv datetime,numeroS int foreign key references Secretaire(numeroS))
create table Medicament(Idmed int primary key,NomMedi nvarchar(50))
create table Ordonnance(IdOrd int primary key,Dateord datetime,Idmed int foreign key references Medicament(Idmed))
create table Analyse(IdAna int primary key,DateAn datetime,DateRetour datetime)
create table Patient (idPat int primary key, NomPat nvarchar(50),PrenomPat nvarchar(50),Sexe nvarchar(50),DateNais datetime,ville nvarchar(50),tel nvarchar(50),StuaTionFami nvarchar(50),GroupeSanguin nvarchar(50),PrixAPayer nvarchar(50),IdOrd int foreign key references Ordonnance(IdOrd),IdAna int foreign key references Analyse(IdAna),IdRdv int foreign key references RendezVous(IdRdv),NumeroM int foreign key references Medecin(NumeroM))
create table Pat (idT int primary key, NomPat nvarchar(50),PrenomPat nvarchar(50),Sexe nvarchar(50),DateNais datetime,ville nvarchar(50),tel nvarchar(50),StuaTionFami nvarchar(50),GroupeSanguin nvarchar(50))

insert into Medecin values(1,'nabil','ayouch',123,0631267652),(2,'amine','mouhi',345,0689756412),(3,'hamza','lehro',567,068975413)
insert into Secretaire values(1,'imane','korbi',123,068975462,'2018/06/21'),(2,'laila','abookorbi',345,068989562,'2018/07/30'),(3,'haafsa','elkorbi',567,067135462,'2018/09/25')	
insert into Medicament values(1,'motilum'),(2,'fepache'),(3,'colchimax')			
insert into Ordonnance values(1,'2018/07/30',1),(2,'2018/07/30',1),(3,'2018/07/30',1)
insert into Analyse values(1,'2018/07/30','2018/09/30'),(2,'2018/07/30','2018/09/30'),(3,'2018/07/30','2018/09/30')

select * from Medecin 	
select * from Secretaire 	
select * from RendezVous 	
select * from Medicament
select * from Ordonnance
select * from Analyse 			
select * from Patient 
select * from Pat
				