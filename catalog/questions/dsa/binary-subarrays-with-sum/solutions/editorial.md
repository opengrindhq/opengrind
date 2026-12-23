## Add up every stretch

A stretch can start anywhere and end anywhere from there on. The 0s make it harder: adding one changes the stretch but not its sum. So many stretches can share one end and all reach the goal.

The simplest way is to try every stretch. Fix a start, then take in one number at a time. After each number, compare the sum with `goal`.

The picture below runs this on `nums = [1, 0, 1, 1]` with `goal = 2`. The grid beside the list has a cell for every stretch: the row is its start, the column its end. Each step fills one cell, and a sum of 2 turns green.

<figure data-figure="every-stretch"></figure>

It is correct, because no stretch is skipped. But 30,000 numbers make about 450 million stretches. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many stretches at once.

## Count earlier running totals in a map

Keep one running total from the front of the list. In `[1, 0, 1, 1]` it goes 1, 1, 2, 3.

Look at the stretch `0, 1, 1`. The total at its end is 3. The total just before it was 1. The stretch is what was added in between: 3 − 1 = 2.

So a stretch sums to `goal` exactly when the total before it was the current total minus `goal`. We don't need to add up any stretch. We only ask how many times that earlier total came up.

Keep a table from each running total to the number of times it came up. It starts with total 0 counted once, for stretches that start at the front. For each number:

1. Add it to the running total.
2. Work out the total needed: the running total minus `goal`.
3. Add that total's count in the table to the answer.
4. Count the running total in the table.

The picture below runs this on the same list. Each row of the grid is now labelled with the total before its stretches. Watch the last step: the needed total 1 came up twice, so one look finds two stretches.

<figure data-figure="running-totals"></figure>

A running total like this is called a prefix sum. The table is a hash map.

### Why nothing is missed

Every stretch has one end, and one total just before its start. When we reach that end, the earlier total is already in the table. So each stretch is judged once, at its end, and the table counts every start that works.

The starting entry matters. Without it, `nums = [1]` with `goal = 1` gives 0, because the needed total 0 is not in the table. The answer is 1.

The order matters too: look up first, then count the new total. If `goal` is 0, the needed total is the current one. Counting it first would add an empty stretch.

### Why not one sliding window

A sliding window grows to the right and drops numbers from the left when its sum is too big. It's tempting to count every start inside it. The picture below shows what that counts on our list.

<figure data-figure="at-most"></figure>

It counts the stretches that sum to at most the goal, 9 of them, not the 3 that match. The 6 red ones are those that sum to at most `goal - 1`. So a second window with that lower limit can count them, and we subtract. That is also O(n) time, with O(1) space. It works only because no number is negative.

### Cost

Each number costs one lookup and one update, which take constant time on average. So this is O(n) time. The table can hold up to `n + 1` different totals, so it is O(n) space.
