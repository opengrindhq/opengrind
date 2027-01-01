## Read the whole table for every row

The answer depends on averages, but the table holds single rows. The rows of one category can be scattered anywhere in it.

The simplest way is to take one row and read the whole table for its category. Add up the numbers that match, and count them. The average is the total divided by the count. Do that for every row, and keep the best category seen.

The picture below walks the fourth example. Watch the tinted numbers: they are the rows that count for this step.

<figure data-figure="reread"></figure>

Only a strictly higher average replaces the best. So on a tie, the category that came first stays.

This is correct, because every category is measured in full. But `tea` is measured three times, with the same result each time. With 100,000 rows, that is 10 billion reads. It is O(n²) time and O(1) space, which is too slow.

## Sum and count per category

Each row belongs to one category only. So it can go straight to that category's entry, and we never need to read it again.

What should an entry hold? A total alone isn't enough, because categories have different numbers of rows. An average needs two facts: the total, and how many rows went into it. A hash map finds the entry for a name in one lookup.

<figure data-figure="read-once"></figure>

Notice that no winner is picked while reading. `tea` starts with a 7 and looks best, but its later rows pull its average down to 4. An average is final only after the last row.

### Compare without dividing

Now go through the categories in the order they first appeared, and keep the best. To compare `12 / 3` with `10 / 2`, scale both to 3 × 2 = 6 rows. The first would total 12 × 2 = 24, and the second 10 × 3 = 30. The second is higher.

Each total is multiplied by the other category's count. This is called cross-multiplication. Counts are never negative or zero, so it works for negative totals too.

<figure data-figure="compare-averages"></figure>

`tea` has the biggest total, 12, and still loses. `jam` and `soup` have the same average, and `jam` stays because it came first.

### Why it's correct

Every row adds its number to one total and 1 to one count. So after the last row, each entry holds exactly what its average needs. Cross-multiplying uses only integers, so nothing is rounded.

Ties go to the category that appears first. We check the categories in that order, and replace the best only when the new one is strictly higher. Replacing it on a tie returns `b` on `zero-tie`, where the answer is `a`.

Integer division is the other common slip. On `fraction-gap`, the averages are 1 and 1.5. Cutting both down to 1 makes a false tie and returns `a`, but the answer is `b`.

### Cost

Each row takes one lookup and two additions. Then each category is compared once. That is O(n) time. The map holds one entry for each of the `k` categories, so it is O(k) space, and `k` is at most `n`.

A total can reach 1 billion, and multiplying it by a count goes far past 32 bits. So C++ and Java keep these numbers in 64-bit integers.
