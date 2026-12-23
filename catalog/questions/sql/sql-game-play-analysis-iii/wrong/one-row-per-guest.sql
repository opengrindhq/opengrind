SELECT guest_tag,
       MAX(night_day) AS night_day,
       SUM(games_played) AS games_to_date
FROM game_nights
GROUP BY guest_tag
ORDER BY guest_tag, night_day;
