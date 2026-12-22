-- Загрузка на 1 марта. В день выезда номер уже свободен.
SELECT ROUND(100.0 * COUNT(DISTINCT s.RoomId) / (SELECT COUNT(*) FROM Rooms), 2)
       AS OccupancyPercent
FROM Stays s
JOIN Rooms r ON r.Id = s.RoomId
WHERE date(s.CheckInDate) <= '2025-03-01'
  AND (s.CheckOutDate IS NULL OR s.CheckOutDate = '' OR date(s.CheckOutDate) > '2025-03-01');
