## Grow every stepping number

The rule is easy to check on one number. The trouble is the range: a bound can have 100 digits, so we can't visit every number.

Most numbers break the rule, so we can skip them by building only the ones that keep it. After a 4, the next digit must be 3 or 5. So start from each digit 1 to 9, and keep adding a digit one lower or one higher.

Stop growing a number once it is above `high`, because more digits only make it larger. Don't stop because it is below `low`: 2 is below 20, but it grows into 21.

<figure data-figure="grow"></figure>

This finds every stepping number, because taking digits off its end leads back to its first digit. But nearly every number grows in two ways. With 100 digits there are more than 10^29 stepping numbers. The time is O(L · S), where `L` is the number of digits and `S` is how many stepping numbers lie at or below `high`. The space is O(L²), for the unfinished numbers waiting along one path.

## Walk the digits, count up to each bound

We need the count without the list. Start by getting rid of one end of the range.

<figure data-figure="two-counts"></figure>

So one function is enough: count the stepping numbers from 1 up to a bound.

### When the bound matters

Choose a number's digits from the left. While they match the bound, the next digit is capped by the bound's digit. Once one digit is lower, the number stays below the bound whatever follows.

The picture below counts up to 45, then up to 20. Watch the last column of each grid: only there is the last digit capped.

<figure data-figure="cap"></figure>

The code calls a start that still matches the bound `tight`. It also keeps `started`, which turns true at the first digit that isn't 0. Zeros in front only mean that the number is shorter, so they don't have to follow the rule.

### What can be reused

Below the bound, which digits may follow 12? Only 1 or 3, because it ends in 2. The same digits may follow 32. Everything before the last digit has stopped mattering.

So count the ways to finish once for each last digit, and store them. The picture below adds two more digits to three starts that end in 2. The third start shows the exception.

<figure data-figure="last-digit"></figure>

A stored count belongs to one position and one last digit. It adds up at most two counts from the next position. Choosing digits from the left and storing counts like this is called digit DP.

### Why it is right

Every number up to the bound is one path of digit choices, and no two paths give the same number. A path is skipped only when its count is already stored. So each stepping number is counted once.

A tight start has fewer choices, so it must not share a count with a free one. If `tight` is left out of the stored key, the range 120 to 212 gives 2 instead of 4.

Forgetting to put `low` back is the other common slip. On the range 1 to 3 it gives 2 instead of 3.

### Cost

There are `L` positions, ten last digits, and a few flags. Each state tries up to ten digits. That is O(100 · L) time. At most about 1,200 states are worked out for a 100-digit bound, where growing would need more than 10^29 numbers. The stored counts take O(10 · L) space.
