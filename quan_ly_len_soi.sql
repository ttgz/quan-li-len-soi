create database quan_ly_len_soi
use quan_ly_len_soi
go


create table khachhang(
	ma_kh varchar(10) not null,
	ten_kh nvarchar(50) not null,
	gioi_tinh nvarchar(3) null,
	ngay_sinh datetime null,
	so_dien_thoai varchar(10) null,
	dia_chi nvarchar(100) null

	constraint pk_khachhang primary key(ma_kh)
)

create table nhanvien(
	ma_nv varchar(10) not null,
	ten_nv nvarchar(50) not null,
	gioi_tinh nvarchar(3) null,
	ngay_sinh datetime null,
	so_dien_thoai varchar(10) null,
	dia_chi nvarchar(100) null,
	ten_tk varchar(20) not null,
	mat_khau varchar(20) not null,
	chuc_vu nvarchar(20) not null default N'nhân viên',
	tinh_trang bit not null default 1

	constraint pk_nhanvien primary key(ma_nv)
)

create table donhang(
	ma_dh varchar(10) not null,
	ngay_dat datetime not null default current_timestamp, 
	nv_lap varchar(10),
	kh_dat varchar(10)

	constraint pk_donhang primary key(ma_dh)
)

create table sanpham(
	ma_sp varchar(10) not null,
	ten_sp nvarchar(50) not null,
	mo_ta nvarchar(100) null,
	gia int,
	hang_sx nvarchar(50) null,
	khoi_luong int null,
	xuat_xu nvarchar(50) null,
	tinh_trang bit default 1,
	hinh_anh varchar(50) null
	constraint pk_sanpham primary key(ma_sp)
)

create table phanloai(
	ma_pl varchar(10) not null,
	ten_pl nvarchar(50) not null ,
	so_luong int check(so_luong>=0),
	ma_sp varchar(10)

	constraint pk_phanloai primary key(ma_pl)

)

create table chitietdonhang(
	ma_dh varchar(10) not null,
	ma_pl varchar(10) not null,
	so_luong int check (so_luong >=0) 

	constraint pk_chitietdonhang primary key(ma_dh,ma_pl)
)

go
 
 

alter table donhang
add constraint fk_donhang_nhanvien
	foreign key(nv_lap)
	references nhanvien(ma_nv)


alter table donhang
add constraint fk_donhang_khachhang
	foreign key(kh_dat)
	references khachhang(ma_kh)

alter table chitietdonhang
add constraint fk_chitietdonhang_donhang
	foreign key(ma_dh)
	references donhang(ma_dh)

alter table chitietdonhang
add constraint fk_chitietdonhang_phanloai
	foreign key(ma_pl)
	references phanloai(ma_pl)

alter table phanloai
add constraint fk_phanloai_sanpham
	foreign key(ma_sp)
	references sanpham(ma_sp)


go
insert into khachhang (ma_kh, ten_kh, gioi_tinh,ngay_sinh, so_dien_thoai, dia_chi)
values	('kh001',N'Đặng Khánh Đông', N'Nam','02/17/2004','0363864543',N'Huỳnh Tấn Phát, Quận 7, TP HCM'),
		('kh002',N'Nguyễn Ngọc Hoàng',N'Nam', '03/17/2004','0123456789',N'Huỳnh Tấn Phát, Quận 7, TP HCM'),
		('kh003',N'Nguyễn Bá Kiệt',N'Nam' ,'01/01/2004','0213456789',N'Quận Gò Vấp, TP HCM')

go
insert into nhanvien (ma_nv, ten_nv, gioi_tinh,ngay_sinh, so_dien_thoai, dia_chi, ten_tk, mat_khau, chuc_vu,tinh_trang)
values	('nv01',N'Hoàng',N'Nam','01/01/2004','0123456789',N'Nhà Bè, TP HCM', 'hoang','123',N'nhân viên',1),
		('nv02',N'Kiệt',N'Nam','01/01/2004','0123456789',N'Quận 7, TP HCM', 'kiet','123',N'nhân viên',1),
		('nv03',N'Đông',N'Nam','01/01/2004','0123456789',N'Quận 7, TP HCM', 'dong','123',N'quản lý',1)

go

insert into sanpham (ma_sp, ten_sp,mo_ta, gia, hang_sx, khoi_luong, xuat_xu, tinh_trang, hinh_anh)
values	('l_mct',N'Len milk cotton 50g', N'cỡ sợi: 2mm', 11000, null, 50, N'Việt Nam', 1, null),
		('l_bby',N'Len Baby yarn', N'cỡ sợi: 1.4mm', 19000, null, 40, N'Việt Nam', 1, null),
		('l_ss4',N'Len Susan 4', N'cỡ sợi: 1.6mm', 29000, null, 50, N'Việt Nam', 1, null)

go
insert into phanloai(ma_pl,ten_pl,so_luong,ma_sp)
values	('pl_mct_01',N'Màu 01- Vàng mù tạt',50,'l_mct'),
		('pl_mct_02',N'Màu 02- Hồng Baby',50,'l_mct'),
		('pl_mct_03',N'Màu 03- Cam sữa',50,'l_mct'),
		('pl_bby_01',N'Màu 01- Trắng tinh',50,'l_bby'),
		('pl_bby_02',N'Màu 02- Kem',50,'l_bby'),
		('pl_bby_03',N'Màu 03- Hồng da',50,'l_bby'),
		('pl_ss4_01',N'Màu 01- Vàng mù tạt',50,'l_ss4'),
		('pl_ss4_02',N'Màu 02- Hồng Baby',50,'l_ss4'),
		('pl_ss4_03',N'Màu 03- Cam sữa',50,'l_ss4') 
go
insert into donhang(ma_dh,nv_lap,kh_dat)
values	('dh_01','nv01','kh001'),
		('dh_02','nv01','kh002'),
		('dh_03','nv01','kh001')

go
insert into chitietdonhang(ma_dh,ma_pl,so_luong)
values	('dh_01','pl_mct_03',1),
		('dh_01','pl_mct_02',1),
		('dh_02','pl_mct_03',3),
		('dh_02','pl_mct_02',2),
		('dh_03','pl_mct_03',1),
		('dh_03','pl_ss4_02',1),
		('dh_03','pl_ss4_03',1)

go
create view view_xem_phanloai as
select ma_pl, ten_pl, so_luong
from phanloai

go
create view view_xem_don_hang as
select donhang.ma_dh, donhang.ngay_dat, nhanvien.ten_nv, khachhang.ten_kh
from donhang inner join nhanvien on donhang.nv_lap = nhanvien.ma_nv inner join khachhang on donhang.kh_dat = khachhang.ma_kh

go
create view view_chitietdonhang as
select donhang.ma_dh, phanloai.ten_pl, phanloai.so_luong
from donhang inner join chitietdonhang on donhang.ma_dh = chitietdonhang.ma_dh inner join phanloai on chitietdonhang.ma_pl = phanloai.ma_pl

go
create view view_nhanvien as
select ma_nv, ten_nv, gioi_tinh, ngay_sinh, so_dien_thoai, dia_chi, ten_tk, mat_khau, chuc_vu
from nhanvien

go
create view view_khachhang as
select ma_kh, ten_kh, gioi_tinh,ngay_sinh,so_dien_thoai,dia_chi
from khachhang

go
update sanpham set hang_sx = N'No brand'
update sanpham set hinh_anh = 'chua co anh'
go
create view view_sanpham as
select ma_sp, ten_sp, mo_ta,gia,hang_sx,khoi_luong,xuat_xu,tinh_trang, hinh_anh
from sanpham