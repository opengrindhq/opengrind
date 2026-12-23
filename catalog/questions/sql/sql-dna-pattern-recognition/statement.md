The table `dna_samples` has one row for each DNA sample. `sample_id` is different on every row. `sequence` is a text of letters. It is never `NULL`, but it can be empty.

For every sample, return four flags. Each flag is 1 for yes and 0 for no.

- `starts_atg`: the first three letters are `ATG`.
- `ends_stop`: the last three letters are `TAA`, `TAG` or `TGA`.
- `has_atat`: `ATAT` appears anywhere in the sequence.
- `has_g_run`: three or more `G` appear in a row, anywhere in the sequence.

Capitals matter: `atg` is not `ATG`.

A sample with none of these patterns still gets a row, with four 0 flags.

## Output

Five columns: `sample_id`, `starts_atg`, `ends_stop`, `has_atat` and `has_g_run`, with one row for each sample. Sort by `sample_id`, smallest first.
