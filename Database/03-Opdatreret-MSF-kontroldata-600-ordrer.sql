USE MarrakechStreetFoodDB_V2;
GO

-- =====================================================
-- MARRAKECH STREET FOOD
-- KONTROLDATA – 600 FIKTIVE TESTORDRER
--
-- Periode: juni, juli, august og oktober 2026.
-- Ordrerne er placeret på de oplyste åbningsdage.
--
-- FORMÅL:
-- At dokumentere de 600 fiktive testordrer, der er
-- oprettet til kontrol og test af MSF-databasen.
--
-- STATUS:
-- De 600 ordrer er allerede indlæst i databasen.
-- Dette script opbevares som dokumentation og
-- reference til oprettelsen af kontroldataene.
--
-- VIGTIGT:
-- Kør ikke scriptet igen i den eksisterende database.
-- Det vil forsøge at oprette yderligere 600 ordrer.
--
-- OrderId genereres automatisk og forbliver INT.
-- Visning med # og fire cifre sker i kontrol-SELECT.
-- =====================================================

SET NOCOUNT ON;
SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    -- Kontrol af eksisterende stamdata.
    IF (SELECT COUNT(*) FROM dbo.Product) < 6
        THROW 50001, 'Der mangler produkter i Product.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.Employee WHERE EmployeeId = 2)
       OR NOT EXISTS (SELECT 1 FROM dbo.Employee WHERE EmployeeId = 3)
        THROW 50002, 'Medarbejder 2 og 3 skal findes.', 1;

    IF NOT EXISTS (SELECT 1 FROM dbo.ProductIngredient)
        THROW 50003, 'ProductIngredient mangler stamdata.', 1;

    -- 69 dokumenterede åbningsdage: juni, juli, august og oktober.
    CREATE TABLE #OpenDays
    (
        DayNo INT NOT NULL PRIMARY KEY,
        OpenDate DATE NOT NULL
    );

    INSERT INTO #OpenDays (DayNo, OpenDate)
    VALUES
    (1,'2026-06-12'), (2,'2026-06-13'), (3,'2026-06-14'),
    (4,'2026-06-20'), (5,'2026-06-21'), (6,'2026-06-22'),
    (7,'2026-06-23'), (8,'2026-06-24'), (9,'2026-06-25'),
    (10,'2026-06-26'), (11,'2026-06-27'), (12,'2026-06-28'),
    (13,'2026-06-29'), (14,'2026-06-30'),

    (15,'2026-07-01'), (16,'2026-07-02'), (17,'2026-07-03'),
    (18,'2026-07-04'), (19,'2026-07-05'), (20,'2026-07-06'),
    (21,'2026-07-07'), (22,'2026-07-08'), (23,'2026-07-09'),
    (24,'2026-07-10'), (25,'2026-07-11'), (26,'2026-07-12'),
    (27,'2026-07-13'), (28,'2026-07-14'), (29,'2026-07-15'),
    (30,'2026-07-16'), (31,'2026-07-17'), (32,'2026-07-18'),
    (33,'2026-07-19'), (34,'2026-07-20'), (35,'2026-07-21'),
    (36,'2026-07-22'), (37,'2026-07-23'), (38,'2026-07-24'),
    (39,'2026-07-25'), (40,'2026-07-26'), (41,'2026-07-27'),
    (42,'2026-07-28'), (43,'2026-07-29'), (44,'2026-07-30'),
    (45,'2026-07-31'),

    (46,'2026-08-01'), (47,'2026-08-02'), (48,'2026-08-03'),
    (49,'2026-08-04'), (50,'2026-08-05'), (51,'2026-08-06'),
    (52,'2026-08-07'), (53,'2026-08-08'), (54,'2026-08-09'),
    (55,'2026-08-15'), (56,'2026-08-16'), (57,'2026-08-22'),
    (58,'2026-08-23'), (59,'2026-08-29'), (60,'2026-08-30'),

(61,'2026-10-10'), (62,'2026-10-11'), (63,'2026-10-12'),
(64,'2026-10-13'), (65,'2026-10-14'), (66,'2026-10-15'),
(67,'2026-10-16'), (68,'2026-10-17'), (69,'2026-10-18');

    -- 48 åbningsdage får 9 ordrer og 21 åbningsdage får 8 ordrer = 600.
    CREATE TABLE #OrderSource
    (
        OrderSeq INT NOT NULL PRIMARY KEY,
        EmployeeId INT NOT NULL,
        OrderDate DATETIME2 NOT NULL,
        Status NVARCHAR(30) NOT NULL
    );

    ;WITH DailyCounts AS
    (
        SELECT
            DayNo,
            OpenDate,
            8 + CASE WHEN DayNo <= 48 THEN 1 ELSE 0 END AS OrdersThisDay
        FROM #OpenDays
    ),
    ExpandedOrders AS
    (
        SELECT
            d.DayNo,
            d.OpenDate,
            ROW_NUMBER() OVER (ORDER BY d.DayNo, n.N) AS OrderSeq,
            n.N AS DailyOrderNo
        FROM DailyCounts d
        CROSS APPLY
        (
            SELECT TOP (d.OrdersThisDay)
                ROW_NUMBER() OVER (ORDER BY (SELECT NULL)) AS N
            FROM sys.all_objects
        ) n
    )
    INSERT INTO #OrderSource (OrderSeq, EmployeeId, OrderDate, Status)
    SELECT
        OrderSeq,
        CASE WHEN OrderSeq % 2 = 0 THEN 2 ELSE 3 END,
        DATEADD
        (
            MINUTE,
            CASE
                WHEN MONTH(OpenDate) = 10 THEN
                    600 + ((OrderSeq * 37 + DailyOrderNo * 19) % 360)
                WHEN MONTH(OpenDate) = 7 THEN
                    660 + ((OrderSeq * 37 + DailyOrderNo * 19) % 570)
                ELSE
                    660 + ((OrderSeq * 37 + DailyOrderNo * 19) % 540)
            END,
            CAST(OpenDate AS DATETIME2)
        ),
        CASE
            WHEN OrderSeq % 10 = 0 THEN N'Cancelled'
            ELSE N'Completed'
        END
    FROM ExpandedOrders;

    IF (SELECT COUNT(*) FROM #OrderSource) <> 600
        THROW 50004, 'Ordrekilden indeholder ikke præcis 600 ordrer.', 1;

    -- Opretter ordrer og gemmer deres nye OrderId.
    CREATE TABLE #OrderMap
    (
        OrderSeq INT NOT NULL PRIMARY KEY,
        OrderId INT NOT NULL
    );

    MERGE dbo.[Order] AS Target
    USING #OrderSource AS Source
        ON 1 = 0
    WHEN NOT MATCHED THEN
        INSERT (EmployeeId, OrderDate, Status)
        VALUES (Source.EmployeeId, Source.OrderDate, Source.Status)
    OUTPUT Source.OrderSeq, inserted.OrderId
        INTO #OrderMap (OrderSeq, OrderId);

    -- 2-4 ordrelinjer pr. ordre, fordelt på de eksisterende produkter.
    CREATE TABLE #LineMap
    (
        OrderId INT NOT NULL,
        OrderLineId INT NOT NULL,
        ProductId INT NOT NULL,
        PRIMARY KEY (OrderLineId)
    );

    ;WITH LineNumbers AS
    (
        SELECT 1 AS LineNumber
        UNION ALL SELECT 2
        UNION ALL SELECT 3
        UNION ALL SELECT 4
    ),
    LinesToCreate AS
    (
        SELECT
            os.OrderSeq,
            om.OrderId,
            ln.LineNumber,
            p.ProductId,
            p.Price AS UnitPrice
        FROM #OrderSource os
        INNER JOIN #OrderMap om
            ON om.OrderSeq = os.OrderSeq
        CROSS JOIN LineNumbers ln
        CROSS APPLY
        (
            SELECT ProductId, Price
            FROM dbo.Product
            ORDER BY ProductId
            OFFSET ((os.OrderSeq + ln.LineNumber * 2 - 1) % 6) ROWS
            FETCH NEXT 1 ROWS ONLY
        ) p
        WHERE ln.LineNumber <= 2 + (os.OrderSeq % 3)
    ),
    Choices AS
    (
        SELECT
            l.*,
            protein.ProteinChoiceId,
            spread.SpreadChoiceId
        FROM LinesToCreate l
        OUTER APPLY
        (
            SELECT TOP (1) ppt.ProteinChoiceId
            FROM dbo.ProductProteinType ppt
            WHERE ppt.ProductId = l.ProductId
            ORDER BY ABS(CHECKSUM(l.OrderSeq, l.LineNumber, ppt.ProteinChoiceId))
        ) protein
        OUTER APPLY
        (
            SELECT TOP (1) pst.SpreadChoiceId
            FROM dbo.ProductSpreadType pst
            WHERE pst.ProductId = l.ProductId
            ORDER BY ABS(CHECKSUM(l.OrderSeq, l.LineNumber, pst.SpreadChoiceId))
        ) spread
    )
    INSERT INTO dbo.OrderLine
        (OrderId, ProductId, Quantity, UnitPrice,
         ProteinChoiceId, SpreadChoiceId)
    OUTPUT inserted.OrderId, inserted.OrderLineId, inserted.ProductId
        INTO #LineMap (OrderId, OrderLineId, ProductId)
    SELECT
        OrderId,
        ProductId,
        1 + ((OrderSeq + LineNumber) % 3),
        UnitPrice,
        ProteinChoiceId,
        SpreadChoiceId
    FROM Choices;

    -- Fjerner en eksisterende ingrediens på udvalgte ordrelinjer.
    ;WITH RemovalCandidates AS
    (
        SELECT
            lm.OrderLineId,
            pi.IngredientId,
            ROW_NUMBER() OVER
            (
                PARTITION BY lm.OrderLineId
                ORDER BY pi.IngredientId
            ) AS IngredientNo
        FROM #LineMap lm
        INNER JOIN dbo.ProductIngredient pi
            ON pi.ProductId = lm.ProductId
        WHERE (lm.OrderLineId % 3 = 0 OR lm.OrderLineId % 7 = 0)
          AND pi.IsRemovable = 1
    )
    INSERT INTO dbo.OrderLineRemovedIngredient (OrderLineId, IngredientId)
    SELECT OrderLineId, IngredientId
    FROM RemovalCandidates
    WHERE IngredientNo = 1;

    -- Beregner totalprisen ud fra ordrelinjernes LinePrice.
    UPDATE o
    SET TotalPrice = totals.OrderTotal
    FROM dbo.[Order] o
    INNER JOIN #OrderMap om
        ON om.OrderId = o.OrderId
    CROSS APPLY
    (
        SELECT SUM(ol.LinePrice) AS OrderTotal
        FROM dbo.OrderLine ol
        WHERE ol.OrderId = o.OrderId
    ) totals;

    COMMIT TRANSACTION;
    PRINT '600 fiktive ordrer med ordrelinjer er oprettet.';
END TRY
BEGIN CATCH
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;
    THROW;
END CATCH;
GO

-- Kontrol: antal ordrer pr. måned.
SELECT
    YEAR(OrderDate) AS Aar,
    MONTH(OrderDate) AS Maaned,
    COUNT(*) AS AntalOrdrer
FROM dbo.[Order]
WHERE OrderDate >= '2026-06-01'
  AND OrderDate < '2026-09-01'
GROUP BY YEAR(OrderDate), MONTH(OrderDate)
ORDER BY Aar, Maaned;
GO

-- Kontrol: antal ordrer pr. åbningsdag.
SELECT
    CAST(OrderDate AS DATE) AS Dato,
    COUNT(*) AS AntalOrdrer
FROM dbo.[Order]
WHERE OrderDate >= '2026-06-01'
  AND OrderDate < '2026-09-01'
GROUP BY CAST(OrderDate AS DATE)
ORDER BY Dato;
GO

-- Ordreoversigt: # og fire cifre er kun visningsformat.
SELECT
    '#' + RIGHT('0000' + CAST(o.OrderId AS VARCHAR(10)), 4)
        AS Ordrenummer,
    o.OrderDate AS DatoOgTid,
    o.Status,
    e.Name AS Medarbejder,
    o.TotalPrice AS SamletPris,
    COUNT(ol.OrderLineId) AS AntalOrdrelinjer
FROM dbo.[Order] o
INNER JOIN dbo.Employee e ON e.EmployeeId = o.EmployeeId
LEFT JOIN dbo.OrderLine ol ON ol.OrderId = o.OrderId
WHERE o.OrderDate >= '2026-06-01'
  AND o.OrderDate < '2026-09-01'
GROUP BY o.OrderId, o.OrderDate, o.Status, e.Name, o.TotalPrice
ORDER BY o.OrderDate, o.OrderId;
GO

-- Kontrol: produkter, valg og fjernede ingredienser pr. ordrelinje.
SELECT
    '#' + RIGHT('0000' + CAST(o.OrderId AS VARCHAR(10)), 4)
        AS Ordrenummer,
    p.Name AS Produkt,
    ol.Quantity AS Antal,
    ol.UnitPrice AS Stykpris,
    ol.LinePrice AS Linjepris,
    pr.ProteinName AS Protein,
    s.SpreadName AS Smorelse,
    STRING_AGG(i.Name, ', ') AS FjernedeIngredienser
FROM dbo.[Order] o
INNER JOIN dbo.OrderLine ol ON ol.OrderId = o.OrderId
INNER JOIN dbo.Product p ON p.ProductId = ol.ProductId
LEFT JOIN dbo.ProteinType pr ON pr.ProteinChoiceId = ol.ProteinChoiceId
LEFT JOIN dbo.SpreadType s ON s.SpreadChoiceId = ol.SpreadChoiceId
LEFT JOIN dbo.OrderLineRemovedIngredient r
    ON r.OrderLineId = ol.OrderLineId
LEFT JOIN dbo.Ingredient i ON i.IngredientId = r.IngredientId
WHERE o.OrderDate >= '2026-06-01'
  AND o.OrderDate < '2026-09-01'
GROUP BY
    o.OrderId, ol.OrderLineId, p.Name, ol.Quantity,
    ol.UnitPrice, ol.LinePrice, pr.ProteinName, s.SpreadName
ORDER BY o.OrderId, ol.OrderLineId;
GO
