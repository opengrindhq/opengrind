A lab keeps one row for each DNA sample. Each row of `dna_samples` holds a `sample_id` and the `sequence` of that sample, a string of letters. `sequence` is never NULL, but it can be empty.

For each sample, return four flags. A flag is 1 when its test holds and 0 when it does not.

`starts_atg`: 1 when the first three letters of the sequence are ATG.

`ends_stop`: 1 when the last three letters are one of the stop codons TAA, TAG or TGA.

`has_atat`: 1 when the letters ATAT appear somewhere in the sequence. Occurrences may overlap.

`has_g_run`: 1 when the sequence holds three or more G in a row somewhere. Three G's with another letter between them do not count.

Letters are compared exactly as stored. A lowercase `atg` is not ATG. A sequence shorter than a pattern cannot match it, so its flag is 0. A sequence that is exactly ATG starts with ATG, and a sequence that is exactly TAA ends with a stop codon.

Return one row for every sample, including samples whose four flags are all 0. An empty table gives no rows.

## Output

Five columns: `sample_id`, `starts_atg`, `ends_stop`, `has_atat`, `has_g_run`. One row for each sample, in ascending order of `sample_id`. Each sample appears once.
