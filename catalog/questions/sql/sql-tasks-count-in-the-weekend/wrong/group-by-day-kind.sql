SELECT CASE WHEN strftime('%w', submitted_at) IN ('0', '6') THEN 'weekend' ELSE 'working' END AS kind,
       COUNT(*) AS n
FROM repair_jobs
GROUP BY kind;
