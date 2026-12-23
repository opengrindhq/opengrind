A bakery's website has a search box, and customers can rate the results it shows. Each row of `result_ratings` is one customer's rating of one search result.

- `phrase` is what the customer typed, in lowercase.
- `slot` is the result's place on the page, a whole number from 1 upwards. 1 is the top.
- `stars` is the rating, a whole number from 1 to 5.

No column is ever NULL. `hit_id` is unique, but several rows can have the same phrase, slot and stars. Each of them is a separate rating and counts.

For each phrase, return two numbers, both rounded to 2 decimal places:

- `slot_score`: divide each row's stars by its slot, keeping the fraction, so 3 stars in slot 2 count as 1.5. The score is the average of these values over all the phrase's rows.
- `poor_percent`: a rating is poor when its stars are under 3. This is the percentage of the phrase's rows that are poor, from 0 to 100.

A phrase with no poor rating still gets a row, with a `poor_percent` of 0.

## Output

Three columns, in this order: `phrase`, `slot_score`, `poor_percent`. One row for each phrase, sorted by `phrase` from A to Z.
