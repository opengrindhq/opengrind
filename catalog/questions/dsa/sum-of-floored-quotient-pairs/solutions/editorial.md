## Divide every pair

Each pair is one easy division. The trouble is how many pairs there are, and that dropping the fraction stops us from adding the numbers first and dividing once.

The simplest way is to do every division. For each number, divide it by every number in the list, itself included, and add the whole parts.

The picture below does this for the first example. The row is the number being divided, and the column is the divisor.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is left out. But 100,000 numbers make 10 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Count the numbers at least each multiple

Fix one divisor `d` and think about every number divided by it. The quotient `floor(x / d)` says how many whole `d`s fit in `x`. That is also how many multiples of `d` are at most `x`: for `x` = 5 and `d` = 2, they are 2 and 4.

So we can count multiples in place of dividing. The picture below draws each number of the fourth example as a row of dots, and colours the multiples of 2. Watch the same green dots get counted by row, then by column.

<figure data-figure="two-ways"></figure>

By row, there is one count for each number. By column, there is one count for each multiple: how many numbers are at least that multiple. Both ways count the same dots, so the sums are equal.

### Count who reaches each value

We need "how many numbers are at least `m`" for any `m`, without scanning the list again. First count how many times each value appears. Then go down from the largest value. A number is at least `m` if it equals `m` or is at least `m + 1`, so each answer is one addition. A running total kept this way is called a suffix sum.

<figure data-figure="reach"></figure>

### Walk the multiples

Now take each value `d` that appears in the list. Add the counts at `d`, `2d`, `3d` and so on, up to the largest number. That gives all the quotients by one copy of `d`. If `d` appears twice, both copies divide every number, so multiply the sum by 2.

The picture below runs this on the same four numbers. Watch the counts drop from the upper grid into the divisor's row.

<figure data-figure="multiples"></figure>

### Why nothing is missed

Every pair has a divisor, and every divisor's value gets its turn. In that turn, a number `x` is counted once at each multiple it reaches, which is `floor(x / d)` times in all.

Repeats are the usual trap. A repeated number is already counted twice in the "reach" row when it is being divided. It must also count twice as a divisor. On `[3, 3, 6]`, using each value once gives 4, but the answer is 9.

### Cost

Let `M` be the largest number. A divisor `d` has about `M / d` multiples, so small divisors take many steps and large ones take few. Even if every value from 1 to 100,000 appears, all the walks together take about 1.2 million steps. The sum `M/1 + M/2 + M/3 + …` is called a harmonic sum, and it grows like `M log M`. Counting the list adds `n`, so the time is O(M log M + n). The two rows of counts take O(M) space.

The total can pass what 32 bits hold: 100,000 equal numbers already give 10 billion. Use a 64-bit total and take the remainder as you add.
