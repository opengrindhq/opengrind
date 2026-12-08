SELECT ROUND(100.0 * (SELECT COUNT(DISTINCT client_id) FROM laundry_jobs WHERE returned_on = booked_on) / (SELECT COUNT(DISTINCT client_id) FROM laundry_jobs), 2) AS immediate_percent;
