CREATE DATABASE Week4;

USE Week4;



--Question5
CREATE FUNCTION dbo.CountWords (@sentence NVARCHAR(MAX))
RETURNS INT
AS
BEGIN
    DECLARE @count INT;

    WHILE CHARINDEX('  ', @sentence) > 0
        SET @sentence = REPLACE(@sentence, '  ', ' ');

    SET @sentence = LTRIM(RTRIM(@sentence));

    IF LEN(@sentence) = 0
        SET @count = 0;
    ELSE
        SET @count = LEN(@sentence) - LEN(REPLACE(@sentence, ' ', '')) + 1;

    RETURN @count;
END;