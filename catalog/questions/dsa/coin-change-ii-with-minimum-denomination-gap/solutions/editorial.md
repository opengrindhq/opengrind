## Build every combination, largest coin first

Plain coin change lets any coins mix. Here some denominations can't share a combination, so adding one coin depends on the coins already paid.

Start by building the combinations. To avoid building one twice, fix an order: after a coin, pay only the same coin or a smaller one. Now 3 then 1 is built, and 1 then 3 never is.

This order also makes the gap rule easy to check. Compare each coin with the one paid just before it. Every earlier coin is at least as big, so it is at least as far away.

The picture below pays 4 with coins 1, 2 and 3, and a gap of 2. Each line is a coin paid, and each box is the amount left. Watch for the crossed-out box. It paid a 2 and then a 1, which are too close.

<figure data-figure="build"></figure>

The answer is 3, one for each green box. It is correct, but it builds every combination one coin at a time. With `n` coins and smallest coin `s`, that can take O(n^(target / s)) time. The calls go at most `target / s` deep, which is the space.

Coins 1 to 100 with target 1000 have far too many combinations to build. We need to count them without building them.

## Count by largest coin with a prefix table

Look at the tree again. Its three branches are the combinations whose largest coin is 1, 2 and 3. Every combination has exactly one largest coin. So count each group, then add the groups up.

Take the group whose largest coin is 3, and pay one 3. What is left can be paid in two ways:

- **With another 3 in it.** The largest coin is still 3, so this is the same group at a smaller total.
- **With no more 3s.** Then only coins at least the gap below 3 are allowed. Here that is just the 1.

Sort the coins, and those allowed coins are always the first few. So keep one more grid: row `j` counts the combinations that use only the first `j` coins. This is called a prefix table. For each coin, let `m` be how many coins are far enough below it. Row `m` is the one to read.

The picture below fills both grids on the same example. Each step fills one total for one coin:

- Blue is what is left, paid with smaller coins that are far enough away.
- Orange is what is left, paid with the same coin still the largest.
- Blue plus orange goes in the purple box of the first grid.
- Add the grey box, the ways without this coin, and the sum goes in the second grid.

<figure data-figure="largest"></figure>

Watch what happens when the largest coin is 3. The blue box is in the row "up to 1". It skips the row "up to 2", because 2 is too close to 3.

### Why it's correct

Each combination is counted once, under its largest coin. The blue row already obeys the gap rule among its own coins. Each of them is also far enough below the new coin, so the whole combination obeys it.

Two near misses look right:

- **Dropping only the next smaller coin.** Several coins can be too close. With coins 2, 3 and 4, target 6 and gap 10, this lets a 4 mix with a 2. It returns 3, and the answer is 2.
- **Asking for more than the gap.** A difference of exactly `gap` is allowed. On the example above, `<` in place of `<=` loses 3 + 1 and returns 2.

Take every sum modulo 1000000007 as you go, so the numbers stay small.

### Cost

Each of the `n` coins fills at most `target` boxes, with constant work in each. Finding `m` by scanning the sorted coins adds at most `n` steps for each coin. That is O(n · target + n²) time. The prefix table takes O(n · target) space. It can't shrink to one row, because a coin may need a row from several coins back.
