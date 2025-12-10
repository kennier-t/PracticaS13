USE [PracticaS13]
GO

CREATE PROCEDURE [dbo].[ConsultarCompras]
AS
BEGIN
    SELECT  Id_Compra,
            Descripcion,
            Precio,
            Saldo,
            Estado
    FROM  dbo.Principal
    ORDER BY CASE WHEN Estado = 'Pendiente' THEN 0 ELSE 1 END, Id_Compra
END
GO

CREATE PROCEDURE [dbo].[ConsultarComprasPendientes]
AS
BEGIN
    SELECT  Id_Compra,
            Descripcion,
            Precio,
            Saldo,
            Estado
    FROM  dbo.Principal
    WHERE Estado = 'Pendiente'
    ORDER BY Id_Compra
END
GO

CREATE PROCEDURE [dbo].[ConsultarSaldoCompra]
    @Id_Compra BIGINT
AS
BEGIN
    SELECT  Id_Compra,
            Descripcion,
            Precio,
            Saldo,
            Estado
    FROM  dbo.Principal
    WHERE Id_Compra = @Id_Compra
END
GO

CREATE PROCEDURE [dbo].[RegistrarAbono]
    @Id_Compra BIGINT,
    @Monto DECIMAL(18, 2)
AS
BEGIN
    DECLARE @SaldoActual DECIMAL(18, 5)
    
    SELECT @SaldoActual = Saldo
    FROM dbo.Principal
    WHERE Id_Compra = @Id_Compra
    
    IF @Monto <= @SaldoActual
    BEGIN
        INSERT INTO dbo.Abonos (Id_Compra, Monto, Fecha)
        VALUES (@Id_Compra, @Monto, GETDATE())
        
        DECLARE @NuevoSaldo DECIMAL(18, 5)
        SET @NuevoSaldo = @SaldoActual - @Monto
        
        UPDATE dbo.Principal
        SET Saldo = @NuevoSaldo,
            Estado = CASE WHEN @NuevoSaldo = 0 THEN 'Cancelado' ELSE Estado END
        WHERE Id_Compra = @Id_Compra
    END
END
GO
