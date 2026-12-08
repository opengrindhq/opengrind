SELECT sample_id,
       CASE WHEN substr(sequence, 1, 3) = 'ATG' THEN 1 ELSE 0 END AS starts_atg,
       CASE WHEN substr(sequence, -3) IN ('TAA', 'TAG', 'TGA') THEN 1 ELSE 0 END AS ends_stop,
       CASE WHEN instr(sequence, 'ATAT') > 0 THEN 1 ELSE 0 END AS has_atat,
       CASE WHEN instr(sequence, 'GGG') > 0 THEN 1 ELSE 0 END AS has_g_run
FROM dna_samples
ORDER BY sample_id;
