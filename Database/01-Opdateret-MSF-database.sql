-- =====================================================
-- OPRET DATABASE
-- Opretter databasen, hvis den ikke allerede findes.
-- =====================================================

USE master;
GO

IF DB_ID(N'MarrakechStreetFoodDB_V2') IS NULL
BEGIN
    CREATE DATABASE [MarrakechStreetFoodDB_V2];
END;
GO

-- Vælger databasen, som resten af scriptet skal oprette objekter i.
USE [MarrakechStreetFoodDB_V2];
GO

BEGIN TRY
    BEGIN TRANSACTION;

    -- =====================================================
    -- 1. EMPLOYEE
    -- Gemmer medarbejdernes oplysninger og roller.
    -- EmployeeId fungerer både som PK og medarbejdernummer.
    -- =====================================================

    CREATE TABLE dbo.Employee
    (
        EmployeeId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL,
        EmployeeType NVARCHAR(50) NOT NULL
    );


    -- =====================================================
    -- 2. PRODUCT
    -- Gemmer produkterne fra menukortet med navn og pris.
    -- Single/menu-varianterne er fjernet.
    -- =====================================================

    CREATE TABLE dbo.Product
    (
        ProductId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL UNIQUE,
        Price DECIMAL(10,2) NOT NULL,

        -- RequiresProtein og RequiresSpread er fjernet,
        -- da produktets valgmuligheder allerede registreres
        -- via ProductProteinType og ProductSpreadType.

        -- Produktets pris må ikke være negativ.
        CONSTRAINT CK_Product_Price
            CHECK (Price >= 0)
    );


    -- =====================================================
    -- 3. INGREDIENT
    -- Gemmer ingredienser separat, så samme ingrediens
    -- kan anvendes i flere produkter.
    -- Det reducerer dobbeltregistrering.
    -- =====================================================

    CREATE TABLE dbo.Ingredient
    (
        IngredientId INT IDENTITY(1,1) PRIMARY KEY,
        Name NVARCHAR(100) NOT NULL UNIQUE
    );


    -- =====================================================
    -- 4. PROTEINTYPE
    -- Indeholder de proteiner, kunden kan vælge imellem.
    -- Eksempelvis Kebab, Falafel og Crispy Chicken.
    -- Ingen protein er også en valgmulighed på relevante retter.
    -- =====================================================

    CREATE TABLE dbo.ProteinType
    (
        ProteinChoiceId INT IDENTITY(1,1) PRIMARY KEY,
        ProteinName NVARCHAR(100) NOT NULL UNIQUE
    );


    -- =====================================================
    -- 5. SPREADTYPE
    -- Indeholder de smørelser, kunden kan vælge imellem.
    -- Eksempelvis Hummus og Chilimayo.
    -- Ingen smørelse er også en valgmulighed på relevante retter.
    -- =====================================================

    CREATE TABLE dbo.SpreadType
    (
        SpreadChoiceId INT IDENTITY(1,1) PRIMARY KEY,
        SpreadName NVARCHAR(100) NOT NULL UNIQUE
    );


    -- =====================================================
    -- 6. PRODUCTINGREDIENT
    -- Koblingstabel mellem Product og Ingredient (M:N).
    -- Et produkt kan indeholde flere ingredienser,
    -- og samme ingrediens kan indgå i flere produkter.
    -- =====================================================

    CREATE TABLE dbo.ProductIngredient
    (
        ProductId INT NOT NULL,
        IngredientId INT NOT NULL,
        IsRemovable BIT NOT NULL DEFAULT 0,

        -- Sammensat PK forhindrer dobbeltregistrering.
        CONSTRAINT PK_ProductIngredient
            PRIMARY KEY (ProductId, IngredientId),

        CONSTRAINT FK_ProductIngredient_Product
            FOREIGN KEY (ProductId)
            REFERENCES dbo.Product(ProductId),

        CONSTRAINT FK_ProductIngredient_Ingredient
            FOREIGN KEY (IngredientId)
            REFERENCES dbo.Ingredient(IngredientId)
    );


    -- =====================================================
    -- 7. PRODUCTPROTEINTYPE
    -- Koblingstabel mellem Product og ProteinType (M:N).
    -- Bestemmer, hvilke proteiner hvert produkt tilbyder.
    -- Kun relevante valgmuligheder knyttes til produktet.
    -- =====================================================

    CREATE TABLE dbo.ProductProteinType
    (
        ProductId INT NOT NULL,
        ProteinChoiceId INT NOT NULL,

        CONSTRAINT PK_ProductProteinType
            PRIMARY KEY (ProductId, ProteinChoiceId),

        CONSTRAINT FK_ProductProteinType_Product
            FOREIGN KEY (ProductId)
            REFERENCES dbo.Product(ProductId),

        CONSTRAINT FK_ProductProteinType_Protein
            FOREIGN KEY (ProteinChoiceId)
            REFERENCES dbo.ProteinType(ProteinChoiceId)
    );


    -- =====================================================
    -- 8. PRODUCTSPREADTYPE
    -- Koblingstabel mellem Product og SpreadType (M:N).
    -- Bestemmer, hvilke smørelser hvert produkt tilbyder.
    -- Kun relevante valgmuligheder knyttes til produktet.
    -- =====================================================

    CREATE TABLE dbo.ProductSpreadType
    (
        ProductId INT NOT NULL,
        SpreadChoiceId INT NOT NULL,

        CONSTRAINT PK_ProductSpreadType
            PRIMARY KEY (ProductId, SpreadChoiceId),

        CONSTRAINT FK_ProductSpreadType_Product
            FOREIGN KEY (ProductId)
            REFERENCES dbo.Product(ProductId),

        CONSTRAINT FK_ProductSpreadType_Spread
            FOREIGN KEY (SpreadChoiceId)
            REFERENCES dbo.SpreadType(SpreadChoiceId)
    );


    -- =====================================================
    -- 9. ORDER
    -- Gemmer ordrer med dato, totalpris og status.
    -- Hver ordre er knyttet til én medarbejder.
    -- Status bruges bl.a. til annullering af ordrer.
    -- =====================================================

    CREATE TABLE dbo.[Order]
    (
        OrderId INT IDENTITY(1,1) PRIMARY KEY,
        EmployeeId INT NOT NULL,

        -- Registrerer automatisk dato og tidspunkt.
        OrderDate DATETIME2 NOT NULL
            DEFAULT SYSDATETIME(),

        TotalPrice DECIMAL(10,2) NOT NULL
            DEFAULT 0,

        -- Nye ordrer får automatisk status Created.
        Status NVARCHAR(30) NOT NULL
            DEFAULT N'Created',

        CONSTRAINT FK_Order_Employee
            FOREIGN KEY (EmployeeId)
            REFERENCES dbo.Employee(EmployeeId),

        -- Totalprisen må ikke være negativ.
        CONSTRAINT CK_Order_TotalPrice
            CHECK (TotalPrice >= 0),

        -- Begrænser status til de tilladte værdier.
        CONSTRAINT CK_Order_Status
            CHECK (Status IN (
                N'Created',
                N'Received',
                N'Preparing',
                N'Ready for delivery',
                N'Completed',
                N'Cancelled'
            ))
    );


    -- =====================================================
    -- 10. ORDERLINE
    -- Gemmer de produkter, der indgår i en ordre.
    -- Registrerer antal, pris og kundens konkrete valg
    -- af protein og smørelse.
    -- =====================================================

    CREATE TABLE dbo.OrderLine
    (
        OrderLineId INT IDENTITY(1,1) PRIMARY KEY,
        OrderId INT NOT NULL,
        ProductId INT NOT NULL,
        Quantity INT NOT NULL DEFAULT 1,

        -- Gemmer prisen pr. styk på bestillingstidspunktet.
        UnitPrice DECIMAL(10,2) NOT NULL,

        -- Beregner automatisk antal gange stykpris.
        LinePrice AS
            CONVERT(DECIMAL(10,2), Quantity * UnitPrice)
            PERSISTED,

        -- NULL anvendes, når produktet ikke tilbyder
        -- et protein- eller smørelsesvalg.
        ProteinChoiceId INT NULL,
        SpreadChoiceId INT NULL,

        -- Ordrelinjen skal tilhøre en eksisterende ordre.
        CONSTRAINT FK_OrderLine_Order
            FOREIGN KEY (OrderId)
            REFERENCES dbo.[Order](OrderId),

        -- Produktet skal eksistere i menukortet.
        CONSTRAINT FK_OrderLine_Product
            FOREIGN KEY (ProductId)
            REFERENCES dbo.Product(ProductId),

        -- Det valgte protein skal tilbydes af produktet.
        CONSTRAINT FK_OrderLine_ProductProtein
            FOREIGN KEY (ProductId, ProteinChoiceId)
            REFERENCES dbo.ProductProteinType
                (ProductId, ProteinChoiceId),

        -- Den valgte smørelse skal tilbydes af produktet.
        CONSTRAINT FK_OrderLine_ProductSpread
            FOREIGN KEY (ProductId, SpreadChoiceId)
            REFERENCES dbo.ProductSpreadType
                (ProductId, SpreadChoiceId),

        -- Antal skal være større end nul.
        CONSTRAINT CK_OrderLine_Quantity
            CHECK (Quantity > 0),

        -- Stykprisen må ikke være negativ.
        CONSTRAINT CK_OrderLine_UnitPrice
            CHECK (UnitPrice >= 0)
    );


    -- =====================================================
    -- 11. ORDERLINEREMOVEDINGREDIENT
    -- Koblingstabel mellem OrderLine og Ingredient (M:N).
    -- Registrerer ingredienser, kunden ønsker fjernet.
    -- Ændringen gælder kun den konkrete ordrelinje
    -- og påvirker ikke produktets standardopskrift.
    -- =====================================================

    CREATE TABLE dbo.OrderLineRemovedIngredient
    (
        OrderLineId INT NOT NULL,
        IngredientId INT NOT NULL,

        -- Samme ingrediens kan kun fjernes én gang
        -- fra den samme ordrelinje.
        CONSTRAINT PK_OrderLineRemovedIngredient
            PRIMARY KEY (OrderLineId, IngredientId),

        CONSTRAINT FK_RemovedIngredient_OrderLine
            FOREIGN KEY (OrderLineId)
            REFERENCES dbo.OrderLine(OrderLineId),

        CONSTRAINT FK_RemovedIngredient_Ingredient
            FOREIGN KEY (IngredientId)
            REFERENCES dbo.Ingredient(IngredientId)
    );


    -- =====================================================
    -- ALLE 11 TABELLER ER OPRETTET
    -- COMMIT gemmer ændringerne permanent.
    -- =====================================================

    COMMIT TRANSACTION;

    PRINT 'Alle 11 tabeller er oprettet korrekt.';

END TRY

BEGIN CATCH

    -- Hvis en fejl opstår, fortrydes tabeloprettelserne.
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO


-- =====================================================
-- STORED PROCEDURES
-- Indeholder databaseoperationerne til UC01-UC04.
-- Procedurerne anvender de 11 tabeller, der er oprettet ovenfor.
-- =====================================================


-- =====================================================
-- UC01 – OPRET ORDRE
-- Opretter en ny ordre med medarbejder, dato, tidspunkt
-- og startstatus. Returnerer det nye OrderId til C#.
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.uspCreateOrder
    @EmployeeId INT,
    @OrderId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    -- Opretter ordren med startpris 0 og status Created.
    INSERT INTO dbo.[Order]
        (EmployeeId, OrderDate, TotalPrice, Status)
    VALUES
        (@EmployeeId, SYSDATETIME(), 0, N'Created');

    -- Returnerer det automatisk oprettede ordrenummer.
    SET @OrderId = CONVERT(INT, SCOPE_IDENTITY());
END;
GO


-- =====================================================
-- UC02 – REGISTRER PRODUKTER OG TILPAS ORDRE
-- Opretter en ordrelinje med produkt, antal og kundens valg.
-- Henter produktets aktuelle pris fra Product og gemmer den
-- som UnitPrice. LinePrice beregnes automatisk af databasen.
-- Registrerer fjernede ingredienser på den konkrete ordrelinje
-- og opdaterer ordrens samlede pris.
-- @RemovedIngredientIds sendes som kommaseparerede ID'er,
-- eksempelvis N'2,5,8'. NULL eller tom tekst betyder ingen.
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.uspAddOrderLine
    @OrderId INT,
    @ProductId INT,
    @Quantity INT,
    @ProteinChoiceId INT = NULL,
    @SpreadChoiceId INT = NULL,
    @RemovedIngredientIds NVARCHAR(MAX) = NULL,
    @OrderLineId INT OUTPUT
AS
BEGIN
    SET NOCOUNT ON;
    SET XACT_ABORT ON;

    BEGIN TRY
        BEGIN TRANSACTION;

        DECLARE @UnitPrice DECIMAL(10,2);

        -- Kontrollerer, at ordren findes.
        IF NOT EXISTS
        (
            SELECT 1
            FROM dbo.[Order]
            WHERE OrderId = @OrderId
        )
            THROW 50010, 'Ordren findes ikke.', 1;

        -- Kontrollerer, at produktet findes, og henter prisen.
        SELECT @UnitPrice = Price
        FROM dbo.Product
        WHERE ProductId = @ProductId;

        IF @UnitPrice IS NULL
            THROW 50011, 'Produktet findes ikke.', 1;

        -- Kontrollerer, at antal er større end nul.
        IF @Quantity <= 0
            THROW 50012, 'Antallet skal være større end nul.', 1;

        -- Kontrollerer, at proteinvalg er angivet,
        -- hvis produktet tilbyder proteinvalg.
        IF EXISTS
        (
            SELECT 1
            FROM dbo.ProductProteinType
            WHERE ProductId = @ProductId
        )
        AND @ProteinChoiceId IS NULL
            THROW 50015, 'Der skal vælges et proteinvalg.', 1;

        -- Kontrollerer, at smørelsesvalg er angivet,
        -- hvis produktet tilbyder smørelsesvalg.
        IF EXISTS
        (
            SELECT 1
            FROM dbo.ProductSpreadType
            WHERE ProductId = @ProductId
        )
        AND @SpreadChoiceId IS NULL
            THROW 50016, 'Der skal vælges et smørelsesvalg.', 1;

        -- Opretter ordrelinjen med produktets pris.
        -- LinePrice beregnes automatisk via computed column.
        INSERT INTO dbo.OrderLine
        (
            OrderId,
            ProductId,
            Quantity,
            UnitPrice,
            ProteinChoiceId,
            SpreadChoiceId
        )
        VALUES
        (
            @OrderId,
            @ProductId,
            @Quantity,
            @UnitPrice,
            @ProteinChoiceId,
            @SpreadChoiceId
        );

        -- Returnerer det nye ordrelinjenummer til C#.
        SET @OrderLineId = CONVERT(INT, SCOPE_IDENTITY());

        -- Registrerer de ingredienser, kunden ønsker fjernet.
        IF NULLIF(LTRIM(RTRIM(@RemovedIngredientIds)), N'') IS NOT NULL
        BEGIN
            DECLARE @RemovedIngredients TABLE
            (
                IngredientId INT PRIMARY KEY
            );

            -- Kontrollerer, at alle angivne ID'er er heltal.
            IF EXISTS
            (
                SELECT 1
                FROM STRING_SPLIT(@RemovedIngredientIds, N',')
                WHERE TRY_CONVERT(INT, LTRIM(RTRIM(value))) IS NULL
            )
                THROW 50013, 'Listen over fjernede ingredienser er ugyldig.', 1;

            -- Indlæser ID'erne uden dubletter.
            INSERT INTO @RemovedIngredients (IngredientId)
            SELECT DISTINCT
                TRY_CONVERT(INT, LTRIM(RTRIM(value)))
            FROM STRING_SPLIT(@RemovedIngredientIds, N',');

            -- Kontrollerer, at ingredienserne indgår i produktet
            -- og er markeret som fjernbare i ProductIngredient.
            IF EXISTS
            (
                SELECT 1
                FROM @RemovedIngredients r
                WHERE NOT EXISTS
                (
                    SELECT 1
                    FROM dbo.ProductIngredient pi
                    WHERE pi.ProductId = @ProductId
                      AND pi.IngredientId = r.IngredientId
                      AND pi.IsRemovable = 1
                )
            )
                THROW 50014, 'En ingrediens kan ikke fjernes fra dette produkt.', 1;

            -- Gemmer hver fjernet ingrediens på ordrelinjen.
            INSERT INTO dbo.OrderLineRemovedIngredient
                (OrderLineId, IngredientId)
            SELECT
                @OrderLineId,
                IngredientId
            FROM @RemovedIngredients;
        END;

        -- Genberegner ordrens samlede pris ud fra alle ordrelinjer.
        UPDATE dbo.[Order]
        SET TotalPrice =
        (
            SELECT COALESCE(SUM(LinePrice), 0)
            FROM dbo.OrderLine
            WHERE OrderId = @OrderId
        )
        WHERE OrderId = @OrderId;

        COMMIT TRANSACTION;
    END TRY
    BEGIN CATCH
        -- Ruller alle ændringer tilbage, hvis en operation fejler.
        IF @@TRANCOUNT > 0
            ROLLBACK TRANSACTION;

        THROW;
    END CATCH;
END;
GO


-- =====================================================
-- UC03 – ANNULLER ORDRE
-- Opdaterer ordrens status til Cancelled.
-- Ordrer, der allerede er afsluttet eller annulleret,
-- kan ikke annulleres igen.
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.uspCancelOrder
    @OrderId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kontrollerer, at ordren findes.
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.[Order]
        WHERE OrderId = @OrderId
    )
        THROW 50020, 'Ordren findes ikke.', 1;

    -- Annullerer kun ordrer, der endnu ikke er afsluttet.
    UPDATE dbo.[Order]
    SET Status = N'Cancelled'
    WHERE OrderId = @OrderId
      AND Status IN
      (
          N'Created',
          N'Received',
          N'Preparing',
          N'Ready for delivery'
      );

    -- Giver fejl, hvis ordrens status ikke tillader annullering.
    IF @@ROWCOUNT = 0
        THROW 50021, 'Ordren kan ikke annulleres.', 1;
END;
GO



-- =====================================================
-- OPDATER ORDRESTATUS
-- Opdaterer status på en eksisterende ordre.
-- Status Cancelled skal fortsat håndteres gennem
-- dbo.uspCancelOrder, så annulleringsreglerne bevares.
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.uspUpdateOrderStatus
    @OrderId INT,
    @Status NVARCHAR(30)
AS
BEGIN
    SET NOCOUNT ON;

    -- Kontrollerer, at ordren findes.
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.[Order]
        WHERE OrderId = @OrderId
    )
        THROW 50040, 'Ordren findes ikke.', 1;

    -- Kontrollerer, at status er en tilladt status.
    -- Cancelled håndteres kun via uspCancelOrder.
    IF @Status NOT IN
    (
        N'Created',
        N'Received',
        N'Preparing',
        N'Ready for delivery',
        N'Completed'
    )
        THROW 50041, 'Den valgte ordrestatus er ugyldig.', 1;

    UPDATE dbo.[Order]
    SET Status = @Status
    WHERE OrderId = @OrderId;
END;
GO


-- =====================================================
-- UC04 – SØG ORDRER
-- Søger efter en ordre via ordrenummeret.
-- Returnerer ordreoplysninger til søgefunktionen.
-- Hvis ordren ikke findes, returneres ingen rækker,
-- så C# kan vise beskeden om, at ordren ikke blev fundet.
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.uspSearchOrder
    @OrderId INT
AS
BEGIN
    SET NOCOUNT ON;

    SELECT
        o.OrderId,
        o.EmployeeId,
        o.OrderDate,
        o.TotalPrice,
        o.Status
    FROM dbo.[Order] o
    WHERE o.OrderId = @OrderId;
END;
GO


-- =====================================================
-- UC03 – ANNULLER ORDRE / UC04 – SØG ORDRE
-- Henter en eksisterende ordre ud fra ordrenummeret.
--
-- UC03 – ANNULLER ORDRE:
-- Henter ordreoplysninger, så medarbejderen kan
-- kontrollere ordren, inden den annulleres.
--
-- UC04 – SØG ORDRE:
-- Henter ordreoplysninger, ordrelinjer, produkter,
-- proteinvalg, smørelsesvalg og alle produktets
-- ingredienser med information om fjernede ingredienser.
-- =====================================================

CREATE OR ALTER PROCEDURE dbo.uspGetOrderById
    @OrderId INT
AS
BEGIN
    SET NOCOUNT ON;

    -- Kontrollerer, at ordren findes.
    IF NOT EXISTS
    (
        SELECT 1
        FROM dbo.[Order]
        WHERE OrderId = @OrderId
    )
        THROW 50030, 'Ordren blev ikke fundet.', 1;

    -- Henter ordreoplysninger, ordrelinjer
    -- og alle produktets ingredienser.
    SELECT
        o.OrderId,
        o.EmployeeId,
        o.OrderDate,
        o.TotalPrice,
        o.Status,

        ol.OrderLineId,
        ol.ProductId,
        p.Name AS ProductName,
        ol.Quantity,
        ol.UnitPrice,
        ol.LinePrice,

        ol.ProteinChoiceId,
        pt.ProteinName,

        ol.SpreadChoiceId,
        st.SpreadName,

        -- Produktets standardingredienser.
        i.IngredientId,
        i.Name AS IngredientName,
        pi.IsRemovable,

        -- Viser om ingrediensen er fjernet.
        CASE
            WHEN r.IngredientId IS NOT NULL THEN 1
            ELSE 0
        END AS IsRemoved

    FROM dbo.[Order] o

    LEFT JOIN dbo.OrderLine ol
        ON o.OrderId = ol.OrderId

    LEFT JOIN dbo.Product p
        ON ol.ProductId = p.ProductId

    LEFT JOIN dbo.ProteinType pt
        ON ol.ProteinChoiceId = pt.ProteinChoiceId

    LEFT JOIN dbo.SpreadType st
        ON ol.SpreadChoiceId = st.SpreadChoiceId

    LEFT JOIN dbo.ProductIngredient pi
        ON ol.ProductId = pi.ProductId

    LEFT JOIN dbo.Ingredient i
        ON pi.IngredientId = i.IngredientId

    LEFT JOIN dbo.OrderLineRemovedIngredient r
        ON ol.OrderLineId = r.OrderLineId
        AND pi.IngredientId = r.IngredientId

    WHERE o.OrderId = @OrderId

    ORDER BY ol.OrderLineId, i.IngredientId;
END;
GO