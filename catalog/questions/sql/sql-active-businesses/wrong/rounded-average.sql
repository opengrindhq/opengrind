SELECT t.venue_id AS venue_id
FROM venue_tallies t
JOIN (SELECT tally_kind, ROUND(AVG(tally_count)) AS avg_count
      FROM venue_tallies
      GROUP BY tally_kind) a
  ON a.tally_kind = t.tally_kind
WHERE t.tally_count > a.avg_count
GROUP BY t.venue_id
HAVING COUNT(*) > 1
ORDER BY t.venue_id;
