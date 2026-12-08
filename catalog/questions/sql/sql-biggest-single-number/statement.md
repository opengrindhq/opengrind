A bakery weighs every loaf it bakes and writes each result in the table `loaf_weights`. Each row is one loaf, and `weight_grams` is its weight in whole grams. `weight_grams` is never `NULL`. Two loaves can have the same weight, and the table can hold no loaves at all.

Return the largest weight that occurs exactly once in the table. A weight that occurs two or more times does not count at all. If no weight occurs exactly once, return `NULL`. If the table is empty, return `NULL` as well.

## Output

One column, `weight_grams`, with exactly one row. The row holds the answer, or `NULL` when there is none. The rows can come in any order.
