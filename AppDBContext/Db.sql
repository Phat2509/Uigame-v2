use game
-- SELECT TABLE_NAME
-- FROM INFORMATION_SCHEMA.TABLES
SELECT * FROM NguoiDung;
SELECT * FROM UserCameraSettings;

ALTER TABLE NguoiDung
ADD ConfirmPassword NVARCHAR(256) NOT NULL DEFAULT '';

EXEC sp_rename 'NguoiDung.TenDangNhap', 'Username', 'COLUMN';
EXEC sp_rename 'NguoiDung.MatKhauHash', 'Password', 'COLUMN';

ALTER TABLE NguoiDung
ADD ResetToken NVARCHAR(256) NULL,
    ResetTokenExpiry DATETIME NULL;

ALTER TABLE NguoiDung
ADD CharacterName NVARCHAR(12) NOT NULL DEFAULT '';

ALTER TABLE NguoiDung
DROP COLUMN ResetToken, ResetTokenExpiry, MaNguoiDung;

ALTER TABLE NguoiDung
ADD CharacterName NVARCHAR(12) NOT NULL DEFAULT '';

ALTER TABLE NguoiDung
ADD Character NVARCHAR(12);

ALTER TABLE NguoiDung
DROP COLUMN Character;

ALTER TABLE NguoiDung
DROP COLUMN CharacterName, Character;

SELECT name 
FROM sys.default_constraints 
WHERE parent_object_id = OBJECT_ID('NguoiDung');

ALTER TABLE NguoiDung DROP CONSTRAINT DF__NguoiDung__Chara__3A4CA8FD;

ALTER TABLE NguoiDung DROP COLUMN Character;

EXEC sp_rename 'NguoiDung.Character', 'Name', 'COLUMN';

ALTER TABLE NguoiDung
ADD Avatar NVARCHAR(12);

-- CREATE TABLE UserCameraSettings (
--     UserId INT PRIMARY KEY,
--     Sensitivity FLOAT NOT NULL,
--     SmoothSpeed FLOAT NOT NULL,
--     MinXAngle FLOAT NOT NULL,
--     MaxXAngle FLOAT NOT NULL,
--     MinYAngle FLOAT NOT NULL,
--     MaxYAngle FLOAT NOT NULL
-- );




SELECT 
    f.name AS ForeignKeyName,
    OBJECT_NAME(f.parent_object_id) AS TableName,
    COL_NAME(fc.parent_object_id, fc.parent_column_id) AS ColumnName,
    OBJECT_NAME (f.referenced_object_id) AS ReferencedTableName,
    COL_NAME(fc.referenced_object_id, fc.referenced_column_id) AS ReferencedColumnName
FROM sys.foreign_keys AS f
INNER JOIN sys.foreign_key_columns AS fc 
    ON f.OBJECT_ID = fc.constraint_object_id
WHERE OBJECT_NAME(f.parent_object_id) = 'UserCameraSettings';

ALTER TABLE UserCameraSettings
ADD CONSTRAINT FK_UserCameraSettings_NguoiDung
FOREIGN KEY (UserId) REFERENCES NguoiDung(Id);

SELECT * FROM UserCameraSettings WHERE UserId = 1

INSERT INTO UserCameraSettings (UserId, Sensitivity, SmoothSpeed, MinXAngle, MaxXAngle, MinYAngle, MaxYAngle)
VALUES (1, 2.0, 10.0, -30.0, 30.0, -360.0, 360.0);

ALTER TABLE UserCameraSettings
ADD AudioVolume FLOAT DEFAULT 10; -- Giá trị mặc định = 10 (tương đương max)

SELECT * FROM INFORMATION_SCHEMA.COLUMNS WHERE TABLE_NAME = 'UserCameraSettings';

SELECT AudioVolume FROM UserCameraSettings WHERE AudioVolume IS NULL;

UPDATE UserCameraSettings SET AudioVolume = 10 WHERE AudioVolume IS NULL;

ALTER TABLE UserCameraSettings ALTER COLUMN AudioVolume FLOAT NOT NULL;

SELECT * FROM UserCameraSettings;

ALTER TABLE NguoiDung
ADD Exp INT DEFAULT 0,
    Gold INT DEFAULT 0,
    Score INT DEFAULT 0;


--     UPDATE NguoiDung SET Exp = 0 WHERE Exp IS NULL;
-- UPDATE NguoiDung SET Gold = 0 WHERE Gold IS NULL;
-- UPDATE NguoiDung SET Score = 0 WHERE Score IS NULL;
ALTER TABLE NguoiDung ADD Level INT DEFAULT 1;

-- UPDATE NguoiDung
-- SET Level = 1
-- WHERE Level IS NULL;

UPDATE NguoiDung
SET Exp = 0
WHERE Exp IS NULL;

UPDATE NguoiDung
SET Gold = 0
WHERE Gold IS NULL;

UPDATE NguoiDung
SET Score = 0
WHERE Score IS NULL;

ALTER LOGIN sa ENABLE;
ALTER LOGIN sa WITH PASSWORD = '123456789';


INSERT INTO NguoiDung (Username, Password, Email)
VALUES ('test', '123', 'test@gmail.com')

DROP TABLE UserCameraSettings
DROP DATABASE game