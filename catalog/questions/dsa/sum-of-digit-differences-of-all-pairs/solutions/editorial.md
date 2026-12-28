## Compare every pair

The digit difference of one pair is easy to find. The trouble is how many pairs there are.

For one pair, line up the two numbers and count the places where their digits differ. Do that for every pair and add up the counts.

The picture below runs it on the fourth example, `nums = [345, 325, 328, 365]`. The table has a row for each pair and a column for each place. An orange cell means that pair differs in that place. Watch the table fill one row at a time.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. But 100,000 numbers make about 5 billion pairs. That is O(n² × d) time, where d is the number of digits. Keeping the digits of every number takes O(n) space. We need the total without visiting the pairs.

## Count the digits in each place

The answer is just the number of orange cells in that table. We counted them row by row, but we can also count them column by column. A column is easier, because it involves only one digit of each number.

Take a single place. Counting the pairs that differ there is awkward, because up to ten digits can mix. Counting the ones that agree is simple: two numbers agree only when they show the same digit.

So set every number against every number, in a square of `n × n` cells. If `c` numbers show the same digit, they agree in `c × c` cells. All the other cells differ. The picture below does this for the tens place.

<figure data-figure="one-place"></figure>

The square holds each pair twice, once in each order. A number set against itself always agrees, so it is never among the cells that differ. That leaves `(n × n − same) / 2` pairs that differ, where `same` is the sum of all the `c × c`.

All we needed was how many numbers show each digit. This is counting by digit, one place at a time.

The picture below runs it on the same list, starting from the lowest place. Watch the counts: they alone give the number of blue cells. The square is there only to check against.

<figure data-figure="place-by-place"></figure>

In code, `x / power % 10`, with whole-number division, reads one digit of `x`. `power` is 1 for the units place, then 10, then 100.

### Why it is correct

Each orange cell of the table is one pair that differs in one place. It sits in one row and one column. So adding by columns counts it exactly once, just as adding by rows did.

When every number shows the same digit in a place, the whole square agrees. The formula gives 0, which is right.

### Three mistakes

Forgetting to move `power` reads the units digit again for every place. On `[30, 41, 42]` that returns 6, but the answer is 5. The test `tens-place-matters` catches it.

Forgetting to halve counts each pair twice. On `[10, 19]` that returns 2, but the answer is 1. The test `two-differ-last` catches it.

A 32-bit integer is too small. With 100,000 numbers, `n × n` is already 10 billion, and the total can reach 40 billion. Use a 64-bit type in C++ and Java. The test `random-nine-digit` catches it.

### Cost

Each place takes one pass over the list and one over the ten counts. With d places that is O(n × d) time, and d is at most 9. Only ten counts and a few numbers are kept, so it is O(1) space.
