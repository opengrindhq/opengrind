SELECT ROUND(1.0 * (SELECT COUNT(*) FROM buddy_acceptances) / (SELECT COUNT(*) FROM buddy_requests), 2) AS accept_rate;
