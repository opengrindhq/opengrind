## Count column by column

A board 60 columns wide has more than 2 trillion coverings, so we can't build them one by one. We need to count them without listing them.

Every covering must cover the last column somehow. Step through the picture to see the only two ways.

<figure data-figure="last-column"></figure>

Take the ending off, and what is left is a covering of a narrower board. So the count for `n` columns is the count for `n - 1` plus the count for `n - 2`. The next picture fills in every width up to 5 this way.

<figure data-figure="one-more-column"></figure>

A board with no columns counts as 1 covering, with no dominoes. With 0 there, two columns would give 1, not 2.

**Why it's correct.** Every covering has exactly one ending, so it is counted once. A tempting shortcut splits the board into blocks of two columns and doubles the count for each. The test `three-columns` breaks it.

<figure data-figure="blocks-only"></figure>

**Keep the numbers small.** At 44 columns the count passes `10^9 + 7`. Take the remainder after every sum. It doesn't change the final remainder.

**Cost.** One sum for each column takes O(n) time, and two kept counts take O(1) space. But `n` can be `10^15`. At a billion columns a second, that is more than 11 days.

## Double a block of columns

Adding one column at a time is what's slow. We want to join two wide blocks in one go. So cut a board anywhere, and ask what can cross the cut.

<figure data-figure="cut-in-half"></figure>

Multiply the two sides when nothing crosses, multiply again when a pair crosses, and add. This counts exactly the pair that two-column blocks left out.

To keep joining, each block must know its counts with an end column taken. That makes four counts.

<figure data-figure="four-counts"></figure>

A block of one column has the table `[[1, 1], [1, 0]]`. The 0 is there because its only column can't be taken from both sides.

Now join a block to a copy of itself, and its width doubles: 1, 2, 4, 8 columns and so on. Any width is a sum of some of these. Five columns are 1 + 4. Watch which blocks join the green part.

<figure data-figure="doubling"></figure>

**Why it's correct.** At any cut, either nothing crosses or one pair does. The two products cover both cases, and no covering is in both. The same holds for the other three counts, with the end columns taken as the table says.

**The standard name.** The join is exactly how two matrices are multiplied. So this is raising a matrix to the power `n` by repeated squaring. The counts themselves are the Fibonacci numbers.

**The trap.** The answer is the top left number. The one beside it has an end column taken, so it gives 1 on the first example, not 2. Products also need 64 bits before the remainder, and `BigInt` in JavaScript.

**Cost.** The width doubles on each pass, so 50 passes reach `10^15` columns. That is O(log n) time. Three small tables take O(1) space.
