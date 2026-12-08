SELECT guest_tag,
       night_day,
       SUM(games_played) OVER (
         PARTITION BY guest_tag
         ORDER BY night_day
         ROWS BETWEEN UNBOUNDED PRECEDING AND 1 PRECEDING) AS games_to_date
FROM game_nights
ORDER BY guest_tag, night_day;
