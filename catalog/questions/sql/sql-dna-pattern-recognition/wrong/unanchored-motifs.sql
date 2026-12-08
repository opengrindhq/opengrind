SELECT sample_id,
       CASE WHEN instr(sequence, 'ATG') > 0 THEN 1 ELSE 0 END AS starts_atg,
       CASE WHEN instr(sequence, 'TAA') > 0 OR instr(sequence, 'TAG') > 0 OR instr(sequence, 'TGA') > 0 THEN 1 ELSE 0 END AS ends_stop,
       CASE WHEN instr(sequence, 'ATAT') > 0 THEN 1 ELSE 0 END AS has_atat,
       CASE WHEN instr(sequence, 'GGG') > 0 THEN 1 ELSE 0 END AS has_g_run
FROM dna_samples
ORDER BY sample_id;
