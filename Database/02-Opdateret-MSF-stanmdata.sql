USE MarrakechStreetFoodDB_V2;
GO

SET XACT_ABORT ON;

BEGIN TRY
    BEGIN TRANSACTION;

    IF EXISTS (SELECT 1 FROM dbo.Product)
       OR EXISTS (SELECT 1 FROM dbo.Ingredient)
       OR EXISTS (SELECT 1 FROM dbo.ProteinType)
       OR EXISTS (SELECT 1 FROM dbo.SpreadType)
       OR EXISTS (SELECT 1 FROM dbo.Employee)
       OR EXISTS (SELECT 1 FROM dbo.ProductIngredient)
       OR EXISTS (SELECT 1 FROM dbo.ProductProteinType)
       OR EXISTS (SELECT 1 FROM dbo.ProductSpreadType)
    BEGIN
        ;THROW 50001,
              N'Stamdatatabellerne indeholder allerede data. Stamdata blev ikke indsat.',
              1;
    END;

    -- =====================================================
    -- 1. PRODUCT
    -- Indsætter de seks produkter og deres priser.
    -- =====================================================

    INSERT INTO dbo.Product (Name, Price)
    VALUES
        (N'Royal Wrap', 135.00),
        (N'Crispy Wrap', 65.00),
        (N'French Taco', 95.00),
        (N'Box', 99.00),
        (N'Couscous Vegan', 85.00),
        (N'Couscous Crispy Chicken', 95.00);


    -- =====================================================
    -- 2. INGREDIENT
    -- Hver ingrediens registreres kun én gang.
    -- =====================================================

    INSERT INTO dbo.Ingredient (Name)
    VALUES
        (N'Frisk grønt'),
        (N'Syltede rødløg'),
        (N'Avocado'),
        (N'Revet mozzarella'),
        (N'Dressing'),
        (N'Salatmix'),
        (N'Chilimayo'),
        (N'Pommes frites'),
        (N'Hjemmelavet dressing'),
        (N'Couscous sauce'),
        (N'Kikærter'),
        (N'Dagens grøntsager');


    -- =====================================================
    -- 3. PROTEINTYPE
    -- Indeholder alle proteinmuligheder.
    -- Ingen protein er også en valgmulighed.
    -- =====================================================

    INSERT INTO dbo.ProteinType (ProteinName)
    VALUES
        (N'Crispy Chicken'),
        (N'Kebab'),
        (N'Falafel'),
        (N'Ingen protein');


    -- =====================================================
    -- 4. SPREADTYPE
    -- Indeholder alle smørelsesmuligheder.
    -- Ingen smørelse er også en valgmulighed.
    -- =====================================================

    INSERT INTO dbo.SpreadType (SpreadName)
    VALUES
        (N'Hummus'),
        (N'Chilimayo'),
        (N'Ingen smørelse');


    -- =====================================================
    -- 5. PRODUCTINGREDIENT
    -- Kobler hvert produkt til dets standardingredienser.
    -- Crispy Chicken er et proteinvalg og registreres ikke
    -- som en ingrediens i Ingredient.
    -- =====================================================

    INSERT INTO dbo.ProductIngredient
        (ProductId, IngredientId, IsRemovable)
    SELECT
        p.ProductId,
        i.IngredientId,
        ProduktIngrediens.IsRemovable
    FROM
    (
        VALUES
        -- Royal Wrap
        (N'Royal Wrap', N'Frisk grønt', CAST(1 AS BIT)),
        (N'Royal Wrap', N'Syltede rødløg', CAST(1 AS BIT)),
        (N'Royal Wrap', N'Avocado', CAST(1 AS BIT)),
        (N'Royal Wrap', N'Revet mozzarella', CAST(1 AS BIT)),
        (N'Royal Wrap', N'Dressing', CAST(1 AS BIT)),

        -- Crispy Wrap
        (N'Crispy Wrap', N'Salatmix', CAST(1 AS BIT)),
        (N'Crispy Wrap', N'Syltede rødløg', CAST(1 AS BIT)),
        (N'Crispy Wrap', N'Dressing', CAST(1 AS BIT)),

        -- French Taco
        (N'French Taco', N'Chilimayo', CAST(1 AS BIT)),
        (N'French Taco', N'Pommes frites', CAST(1 AS BIT)),
        (N'French Taco', N'Revet mozzarella', CAST(1 AS BIT)),
        (N'French Taco', N'Hjemmelavet dressing', CAST(1 AS BIT)),

        -- Box
        (N'Box', N'Frisk grønt', CAST(1 AS BIT)),
        (N'Box', N'Pommes frites', CAST(1 AS BIT)),
        (N'Box', N'Hjemmelavet dressing', CAST(1 AS BIT)),

        -- Couscous Vegan
        (N'Couscous Vegan', N'Couscous sauce', CAST(1 AS BIT)),
        (N'Couscous Vegan', N'Kikærter', CAST(1 AS BIT)),
        (N'Couscous Vegan', N'Dagens grøntsager', CAST(1 AS BIT)),

        -- Couscous Crispy Chicken
        (N'Couscous Crispy Chicken', N'Couscous sauce', CAST(1 AS BIT)),
        (N'Couscous Crispy Chicken', N'Kikærter', CAST(1 AS BIT)),
        (N'Couscous Crispy Chicken', N'Dagens grøntsager', CAST(1 AS BIT))
    ) AS ProduktIngrediens(ProductName, IngredientName, IsRemovable)

    INNER JOIN dbo.Product p
        ON p.Name = ProduktIngrediens.ProductName

    INNER JOIN dbo.Ingredient i
        ON i.Name = ProduktIngrediens.IngredientName;


    -- =====================================================
    -- 6. PRODUCTPROTEINTYPE
    -- Alle seks produkter har valget Ingen protein.
    --
    -- Royal Wrap, Crispy Wrap, French Taco og Box
    -- tilbyder desuden Crispy Chicken, Kebab og Falafel.
    --
    -- Couscous Crispy Chicken tilbyder desuden
    -- Crispy Chicken.
    --
    -- Couscous Vegan tilbyder kun Ingen protein.
    -- =====================================================

    -- De fire produkter med alle proteinmuligheder.
    INSERT INTO dbo.ProductProteinType
        (ProductId, ProteinChoiceId)
    SELECT
        p.ProductId,
        pr.ProteinChoiceId
    FROM dbo.Product p
    CROSS JOIN dbo.ProteinType pr
    WHERE p.Name IN
    (
        N'Royal Wrap',
        N'Crispy Wrap',
        N'French Taco',
        N'Box'
    );

    -- Couscous Crispy Chicken har Crispy Chicken
    -- eller Ingen protein.
    INSERT INTO dbo.ProductProteinType
        (ProductId, ProteinChoiceId)
    SELECT
        p.ProductId,
        pr.ProteinChoiceId
    FROM dbo.Product p
    CROSS JOIN dbo.ProteinType pr
    WHERE p.Name = N'Couscous Crispy Chicken'
      AND pr.ProteinName IN
      (
          N'Crispy Chicken',
          N'Ingen protein'
      );

    -- Couscous Vegan har kun Ingen protein.
    INSERT INTO dbo.ProductProteinType
        (ProductId, ProteinChoiceId)
    SELECT
        p.ProductId,
        pr.ProteinChoiceId
    FROM dbo.Product p
    CROSS JOIN dbo.ProteinType pr
    WHERE p.Name = N'Couscous Vegan'
      AND pr.ProteinName = N'Ingen protein';


    -- =====================================================
    -- 7. PRODUCTSPREADTYPE
    -- Alle seks produkter har valget Ingen smørelse.
    --
    -- Royal Wrap og Crispy Wrap tilbyder desuden
    -- Hummus og Chilimayo.
    --
    -- French Taco, Box, Couscous Vegan og
    -- Couscous Crispy Chicken tilbyder kun Ingen smørelse.
    -- =====================================================

    -- Alle produkter får Ingen smørelse.
    INSERT INTO dbo.ProductSpreadType
        (ProductId, SpreadChoiceId)
    SELECT
        p.ProductId,
        s.SpreadChoiceId
    FROM dbo.Product p
    CROSS JOIN dbo.SpreadType s
    WHERE s.SpreadName = N'Ingen smørelse';

    -- Royal Wrap og Crispy Wrap får også Hummus og Chilimayo.
    INSERT INTO dbo.ProductSpreadType
        (ProductId, SpreadChoiceId)
    SELECT
        p.ProductId,
        s.SpreadChoiceId
    FROM dbo.Product p
    CROSS JOIN dbo.SpreadType s
    WHERE p.Name IN
    (
        N'Royal Wrap',
        N'Crispy Wrap'
    )
      AND s.SpreadName IN
      (
          N'Hummus',
          N'Chilimayo'
      );


    -- =====================================================
    -- 8. EMPLOYEE
    -- Registrerer virksomhedens seks medarbejdere.
    -- EmployeeType angiver medarbejderens rolle.
    -- =====================================================

    INSERT INTO dbo.Employee (EmployeeType, Name)
    VALUES
        (N'Admin', N'Administrator'),
        (N'Cashier', N'Amal'),
        (N'Cashier', N'Youssef'),
        (N'Kitchen', N'Ilyas'),
        (N'Kitchen', N'Aisha'),
        (N'Kitchen', N'Karim');


    -- =====================================================
    -- STAMDATA ER INDSAT
    -- COMMIT gemmer ændringerne permanent.
    -- =====================================================

    COMMIT TRANSACTION;

    PRINT 'Stamdata er indsat korrekt.';

END TRY

BEGIN CATCH

    -- Ved fejl fortrydes alle indsættelserne.
    IF @@TRANCOUNT > 0
        ROLLBACK TRANSACTION;

    THROW;

END CATCH;
GO


-- =====================================================
-- KONTROL 1
-- Viser produkterne og deres priser.
-- =====================================================

SELECT
    ProductId,
    Name,
    Price
FROM dbo.Product
ORDER BY ProductId;


-- Viser produktets ingredienser og om de kan fjernes.
SELECT
    p.Name AS ProductName,
    i.Name AS IngredientName,
    pi.IsRemovable
FROM dbo.ProductIngredient pi
INNER JOIN dbo.Product p
    ON p.ProductId = pi.ProductId
INNER JOIN dbo.Ingredient i
    ON i.IngredientId = pi.IngredientId
ORDER BY p.ProductId, i.IngredientId;


-- =====================================================
-- KONTROL AF MEDARBEJDERE
-- Viser alle medarbejdere med deres ID, navn og rolle.
-- =====================================================

SELECT
    EmployeeId,
    Name,
    EmployeeType
FROM dbo.Employee
ORDER BY EmployeeId;
GO


-- =====================================================
-- KONTROL 2
-- Viser antal registreringer i stamdatatabellerne.
-- =====================================================

SELECT N'Product' AS Tabel, COUNT(*) AS Antal
FROM dbo.Product

UNION ALL

SELECT N'Ingredient', COUNT(*)
FROM dbo.Ingredient

UNION ALL

SELECT N'ProteinType', COUNT(*)
FROM dbo.ProteinType

UNION ALL

SELECT N'SpreadType', COUNT(*)
FROM dbo.SpreadType

UNION ALL

SELECT N'ProductIngredient', COUNT(*)
FROM dbo.ProductIngredient

UNION ALL

SELECT N'ProductProteinType', COUNT(*)
FROM dbo.ProductProteinType

UNION ALL

SELECT N'ProductSpreadType', COUNT(*)
FROM dbo.ProductSpreadType;
GO


-- =====================================================
-- KONTROL 3
-- Viser alle proteinvalg pr. produkt.
-- =====================================================

SELECT
    p.Name AS ProductName,
    pt.ProteinName
FROM dbo.ProductProteinType ppt
INNER JOIN dbo.Product p
    ON p.ProductId = ppt.ProductId
INNER JOIN dbo.ProteinType pt
    ON pt.ProteinChoiceId = ppt.ProteinChoiceId
ORDER BY p.ProductId, pt.ProteinChoiceId;


-- =====================================================
-- KONTROL 4
-- Viser alle smørelsesvalg pr. produkt.
-- =====================================================

SELECT
    p.Name AS ProductName,
    st.SpreadName
FROM dbo.ProductSpreadType pst
INNER JOIN dbo.Product p
    ON p.ProductId = pst.ProductId
INNER JOIN dbo.SpreadType st
    ON st.SpreadChoiceId = pst.SpreadChoiceId
ORDER BY p.ProductId, st.SpreadChoiceId;
GO
