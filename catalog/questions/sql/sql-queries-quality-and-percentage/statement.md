A bakery's website has a search box. Each row of `result_ratings` is one search result that a customer saw and rated.

- `phrase` is the word or words the customer typed, always in lowercase.
- `slot` is the place where the result was shown on the page, a whole number from 1 upwards. 1 is the top.
- `stars` is the rating the customer gave that result, a whole number from 1 to 5.

No column is ever NULL. The same phrase and slot can appear in several rows, because several customers can see the same result.

For each phrase, return two numbers.

- `slot_score`: for each row, divide its stars by its slot, using exact decimals (so a rating of 3 in slot 2 counts as 1.5). Average those values over all rows of the phrase, and round the average to 2 decimal places.
- `poor_percent`: the share of the phrase's rows whose stars are under 3, as a percentage of all the phrase's rows, rounded to 2 decimal places. A value of 100 means every row for the phrase is under 3.

Include every phrase that has at least one row, even when none of its ratings is under 3.

## Output

Three columns, in this order: `phrase`, `slot_score`, `poor_percent`. One row per phrase, sorted by `phrase` in ascending order, from A to Z.
