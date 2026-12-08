A bicycle repair chain runs several shops. Each row of `technicians` is one technician. `shop` is the name of the shop where the technician works, and `monthly_pay` is that technician's pay for a month, as a whole number. No column is ever NULL. A shop with no technicians has no rows.

For each shop, line up its technicians from the lowest `monthly_pay` to the highest. When two technicians have the same pay, the one with the lower `tech_id` comes first. Every technician then holds a place in that line: the first place, the second place, and so on up to the number of technicians in the shop.

Return the technician who holds the middle place. If the shop has an odd number of technicians, that is one technician. If it has an even number, return the two technicians who hold the two middle places. Return the values as stored. Do not round or average anything.

## Output

Three columns: `shop`, `tech_id` and `monthly_pay`. Order the rows by `shop` from A to Z, then by `monthly_pay` from lowest to highest, then by `tech_id` from lowest to highest.
