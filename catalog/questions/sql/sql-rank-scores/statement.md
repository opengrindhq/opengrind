A village bake-off gives every entry a total of judges' points. Each row of `bake_entries` is one entry. `points` is that total, a whole number that is never NULL. Two entries can have the same total, and several entries can share one total.

Give each distinct value of `points` a place. The highest total is place 1. Entries with the same total share that place, and the next lower total takes the next place number. No place number is skipped. For example, if two entries tie for first, the next total is place 2.

Return one row for each distinct total, with its place. If the table is empty, return no rows. Nothing needs rounding.

## Output

Two columns: `points` and `place`. One row for each distinct total, ordered by `points` from highest to lowest. Each total appears once.
