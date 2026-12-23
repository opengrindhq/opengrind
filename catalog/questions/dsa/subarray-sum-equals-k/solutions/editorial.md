## Add up every piece

A piece can start anywhere and end anywhere after that. The numbers can be negative, so a sum can go up, come back down, and reach `k` more than once.

The simplest way is to try every piece. Fix a start, then take in one number at a time. After each number, compare the sum with `k`.

The picture below runs this on `nums = [2, 1, -1, 3]` with `k = 3`. The grid beside the list has a cell for every piece: the row is its start, the column its end. Each step fills one cell, and a sum of 3 turns green.

<figure data-figure="every-piece"></figure>

It is correct, because no piece is skipped. But 20,000 numbers make about 200 million pieces. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many pieces at once.

## Count earlier running totals in a map

Keep one running total from the front of the list. In `[2, 1, -1, 3]` it goes 2, 3, 2, 5.

Look at the piece `1, -1, 3`. The total at its end is 5. The total just before it was 2. The piece is what was added in between: 5 − 2 = 3.

So a piece sums to `k` exactly when the total before it was the current total minus `k`. We don't need to add up any piece. We only ask how many times that earlier total came up.

Keep a table from each running total to the number of times it came up. It starts with total 0 counted once, for pieces that start at the front. For each number:

1. Add it to the running total.
2. Work out the total needed: the running total minus `k`.
3. Add that total's count in the table to the answer.
4. Count the running total in the table.

The picture below runs this on the same list. Each row of the grid is now labelled with the total before its pieces. Watch the last step: the needed total 2 came up twice, so one look finds two pieces.

<figure data-figure="running-totals"></figure>

A running total like this is called a prefix sum. The table is a hash map.

### Why nothing is missed

Every piece has one end, and one total just before its start. When we reach that end, the earlier total is already in the table. So each piece is judged once, at its end, and the table counts every start that works.

The count matters. A table that only remembers whether a total was seen finds one piece at that last step, not two.

The order matters too: look up first, then count the new total. If `k` is 0, the needed total is the current one. Counting it first would add an empty piece.

### Why not a sliding window

A sliding window grows to the right and drops numbers from the left when its sum is too big. That works when every number is positive, and `k` too. The picture below shows it on our list.

<figure data-figure="window"></figure>

The window tries one start for each end. With a negative number or a zero, several starts can work for the same end.

### Cost

Each number costs one lookup and one update, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different totals, so it is O(n) space.
