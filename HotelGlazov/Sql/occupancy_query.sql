-- Процент загрузки номерного фонда на выбранную дату
-- Количество проданных ночей / общее количество номеров * 100

SELECT ROUND(
    (
        SELECT COUNT(*)
        FROM Stays
        WHERE date(CheckInDate) <= date('2025-03-01')
          AND (CheckOutDate IS NULL OR date(CheckOutDate) > date('2025-03-01'))
    ) * 100.0 /
    (
        SELECT COUNT(*)
        FROM Rooms
    ),
    2
) AS OccupancyPercent;
