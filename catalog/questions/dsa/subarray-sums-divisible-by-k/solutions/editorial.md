## Add up every piece and test each total

A piece can start anywhere and end anywhere after that. The numbers can be negative, so a longer piece doesn't mean a larger sum. A sum can hit a multiple of `k`, leave it, and hit another.

The simplest way is to try every piece. Fix a start, then take in one number at a time. After each number, check whether the sum divides by `k` with nothing left over.

The picture below runs this on `nums = [2, -3, 4, 2]` with `k = 3`. The grid beside the list has a cell for every piece: the row is its start, the column its end. Each step fills one cell, and a multiple of 3 turns green.

<figure data-figure="every-piece"></figure>

It is correct, because no piece is skipped. But 30,000 numbers make about 450 million pieces. That is O(n²) time and O(1) space, which is too slow. We need a way to settle many pieces at once.

## Count the earlier running totals with each remainder

Keep one running total from the front of the list. In `[2, -3, 4, 2]` it goes 2, -1, 3, 5.

Look at the last two numbers, `4, 2`. The total at their end is 5. The total just before them was -1. So the piece sums to 5 − (−1) = 6, a multiple of 3.

Now split both totals into a multiple of 3 and a remainder: 5 is 3 + 2, and -1 is -3 + 2. Subtract one from the other, and the 2s cancel. Only multiples of 3 are left.

So a piece sums to a multiple of `k` exactly when the totals before it and at its end leave the same remainder. We only ask how many earlier totals left the remainder we have now.

Keep a table with one counter for each remainder from 0 to `k - 1`. Remainder 0 starts at one, for the empty total before the first number. For each number:

1. Add it to the last remainder, and take the new remainder.
2. Look up that remainder's counter, and add it to the answer.
3. Raise that counter by one.

We carry the remainder and not the whole total. Dropping multiples of `k` along the way doesn't change what is left over.

The picture below runs this on the same list. The grid's labels are now remainders, so a green cell is one whose two labels match. Watch the last step: remainder 2 came up twice before, so one look finds two pieces.

<figure data-figure="matching-remainders"></figure>

A running total like this is called a prefix sum.

### Why nothing is missed

Every piece has one end, and one total just before its start. When we reach that end, the earlier total is already in the table. So each piece is judged once, at its end, and the counter covers every start that works.

The empty total matters. With `nums = [5]` and `k = 5`, the one good piece starts at the first number. Without that first entry, the answer comes out as 0.

### When the remainder goes negative

Python's `%` gives a remainder from 0 to `k - 1`. In C++, Java and JavaScript, `-1 % 3` is `-1`, not 2. The picture below runs the same list and leaves that sign in. It finds two pieces, where the answer is four.

<figure data-figure="signed-remainder"></figure>

The fix is `(carried % k + k) % k`, which always lands from 0 to `k - 1`.

### Cost

Each number costs one lookup and one update. Setting up the counters takes `k` steps. So this is O(n + k) time, and the counters take O(k) space.
