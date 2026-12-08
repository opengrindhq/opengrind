SELECT a.guest_tag AS guest_tag,
       a.night_day AS night_day,
       (SELECT SUM(b.games_played)
        FROM game_nights b
        WHERE b.guest_tag = a.guest_tag
          AND b.night_day <= a.night_day) AS games_to_date
FROM game_nights a
ORDER BY a.guest_tag, a.night_day;
