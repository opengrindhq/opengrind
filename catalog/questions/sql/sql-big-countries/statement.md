Each row of `atlas_regions` is one country. `region_label` is its name, and no two countries share a name. `land_km2` is its land area in square kilometres, and `headcount` is its population. No column is ever NULL.

A country is big when at least one of these is true:

- Its land area is at least 500000 square kilometres.
- Its population is at least 40000000 (40 million) people.

"At least" includes a value exactly on the threshold.

Return the name of every big country.

## Output

One column, `region_label`, with one row for each big country, in ascending order of `region_label`. If no country is big, return no rows.
