A quiz app keeps an atlas of countries. Each row of `atlas_regions` is one country. `region_label` is the country name and is unique. `land_km2` is its land area in square kilometres, and `headcount` is its population in people. Neither column is ever NULL.

A country is big when its land area is at least 500000 square kilometres, or its population is at least 40000000 people. Each threshold includes the value exactly on it. A country needs only one of the two measures to be big. It can be big by land, by population, by both, or by neither.

Return the name of every big country. If no country is big, return no rows. If the table is empty, return no rows too.

## Output

One column, `region_label`, with one row for each big country. The rows come in ascending order of `region_label`. Each name appears once, so the order is fixed.
