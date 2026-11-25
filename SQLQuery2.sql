CREATE TABLE [user](
userId varchar primary key, 
username varchar(250) unique not null,
password varchar not null,
email varchar(150) null,
phonenumber varchar(20) null,
lastlogindate datetime null,
verified bit default(0) not null,
dateupdated datetime null, 
datecreated datetime not null
)



