SELECT sample_id,
       CASE WHEN sequence LIKE 'ATG%' THEN 1 ELSE 0 END AS starts_atg,
       CASE WHEN sequence LIKE '%TAA' OR sequence LIKE '%TAG' OR sequence LIKE '%TGA' THEN 1 ELSE 0 END AS ends_stop,
       CASE WHEN sequence LIKE '%ATAT%' THEN 1 ELSE 0 END AS has_atat,
       CASE WHEN sequence LIKE '%GGG%' THEN 1 ELSE 0 END AS has_g_run
FROM dna_samples
ORDER BY sample_id;
