SELECT sample_id,
       CASE WHEN sequence GLOB 'ATG*' THEN 1 ELSE 0 END AS starts_atg,
       CASE WHEN sequence GLOB '*TAA' OR sequence GLOB '*TAG' OR sequence GLOB '*TGA' THEN 1 ELSE 0 END AS ends_stop,
       CASE WHEN sequence GLOB '*ATAT*' THEN 1 ELSE 0 END AS has_atat,
       CASE WHEN sequence GLOB '*GGG*' THEN 1 ELSE 0 END AS has_g_run
FROM dna_samples
WHERE sequence GLOB 'ATG*'
   OR sequence GLOB '*TAA' OR sequence GLOB '*TAG' OR sequence GLOB '*TGA'
   OR sequence GLOB '*ATAT*'
   OR sequence GLOB '*GGG*'
ORDER BY sample_id;
