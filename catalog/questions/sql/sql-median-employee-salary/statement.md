A bicycle repair chain runs several shops. Each row of `technicians` is one technician, with a unique `tech_id`, the `shop` where they work, and `monthly_pay`, a whole number. No column is ever `NULL`.

In each shop, line up the technicians from the lowest `monthly_pay` to the highest. If two have the same pay, the one with the lower `tech_id` comes first.

Return the technician in the middle of each shop's line. A shop with an odd number of technicians has one in the middle. A shop with an even number has two, so return both. Give each pay as stored, with no averaging.

## Output

Three columns: `shop`, `tech_id` and `monthly_pay`. Order the rows by `shop` from A to Z, then by `monthly_pay` from lowest to highest, then by `tech_id` from lowest to highest.
