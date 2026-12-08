SELECT v.venue_id AS venue_id
FROM (SELECT DISTINCT venue_id FROM venue_tallies) v
WHERE (SELECT COUNT(*)
       FROM venue_tallies t
       WHERE t.venue_id = v.venue_id
         AND t.tally_count > (SELECT AVG(u.tally_count)
                              FROM venue_tallies u
                              WHERE u.tally_kind = t.tally_kind)) > 1
ORDER BY v.venue_id;
