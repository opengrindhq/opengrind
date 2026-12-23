Each row of `bake_entries` is one entry in a village bake-off. `points` is the judges' total for that entry: a whole number, never NULL. Several entries can have the same total.

Give each different total a place. The highest total is place 1, and each next lower total takes the next number. Entries that tie share one place, and no number is skipped after a tie: if two entries tie for first, the next total is place 2.

## Output

Two columns: `points` and `place`. Return one row for each different total, ordered by `points` from highest to lowest. An empty table gives no rows.
