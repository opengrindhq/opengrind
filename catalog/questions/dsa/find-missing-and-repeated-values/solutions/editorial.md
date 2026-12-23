## Sort the values and scan

The grid is in no order, so neither number stands out. A second 9 can sit anywhere, and a missing 4 leaves no empty cell.

Sorting gives the values an order to break. Put every cell in one list and sort it. A clean grid would now read 1, 2, 3 and so on, up to `n * n`.

So walk the list and keep `expected`, the smallest number not yet accounted for. If the value is `expected`, move on. If it is one less, we just met it, so it is the repeated number. If it is more, the walk has jumped past `expected`, which is the missing number.

The picture below walks the second example.

<figure data-figure="sort-walk"></figure>

The missing number can sit at either end of the range. Looking only for a gap between neighbours fails there: it finds no missing number in `[[2, 2], [3, 4]]`, where 1 is missing. The test `missing-first` catches it. If the walk ends and nothing was skipped, the largest number is the missing one.

There are `n * n` cells. Sorting them takes O(n² log n) time, and the sorted list takes O(n²) space.

## Count how often each value appears

We don't need the values in order. We only need to know how often each one appears.

Every value is between 1 and `n * n`, so it can be a position in a list of counts. This list is called a frequency array. Read each cell and add one to the count of its value. Then one pass over the counts finds the 2 and the 0.

<figure data-figure="tally"></figure>

The list needs `n * n + 1` places, because position 0 is never used. The pass must also reach `n * n` itself. A loop that stops one short finds no missing number in `[[2, 1], [2, 3]]`, where it is 4. The test `missing-last` catches it.

Each cell is read once, so this takes O(n²) time. The counts take O(n²) space.

## Compare totals of values and of squares

Can we find both numbers without keeping a count for each? Compare the grid with the full range, 1 to `n * n`, using totals.

Subtract the range's total from the grid's total. Every number that is in both cancels. Only two are left over: one extra copy of the repeated number, and the missing number, which only the range has. So the difference is `repeated - missing`.

The picture below reads the cells one at a time. Watch what is never crossed out.

<figure data-figure="cancel"></figure>

That is one fact about two unknown numbers. In this example the difference is 5, which fits 9 and 4, but also 8 and 3. We need a second fact.

Add up the squares too. The same numbers cancel, which leaves `repeated² - missing²`. That equals `(repeated - missing) × (repeated + missing)`. We know the first part, so dividing by it gives the sum.

The table below holds every possible pair. Each fact leaves one line of pairs, and the lines cross at the answer.

<figure data-figure="two-lines"></figure>

### Why it always works

The two numbers are different, so we never divide by zero. The division is always exact, because the difference is a factor of the squares' difference. The difference may be negative: `[[2, 1], [1, 4]]` gives -2. The squares then give -8, the sum is 4, and the answer is still `[1, 3]`.

The range's totals need no loop. With `N = n * n`, the numbers 1 to N add up to `N(N + 1) / 2`, and their squares to `N(N + 1)(2N + 1) / 6`.

For `n = 50`, the squares add up to more than 5 billion. That overflows a 32-bit integer, so use 64 bits in C++ and Java.

### Cost

Each cell is read once, so this takes O(n²) time. Only a few numbers are kept, so it takes O(1) extra space.
