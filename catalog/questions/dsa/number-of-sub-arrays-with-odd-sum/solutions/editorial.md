## Add up every run

A run can start anywhere and end anywhere after that. Its total can turn odd, turn even again, and turn back. So a longer run tells us nothing about a shorter one at first sight.

The simplest way is to try every run. For each start and each end, add up the numbers and see whether the total is odd.

The picture below does this on the first example, `[2, 1, 4, 3]`. The grid has a cell for every run: the row is its start, the column its end. Odd totals turn green.

<figure data-figure="every-run"></figure>

It is correct, because no run is skipped. But most of the adding is repeated. These 10 runs take 20 additions, and 100,000 numbers make about 5 billion runs. That is O(n³) time and O(1) space.

## Running total from each start

The run from 0 to 2 is the run from 0 to 1 with one more number. So keep the total while the end moves right, and add only the new number.

The picture below fills the same grid. Each total comes from the one on its left. In the list, the numbers already added are grey and the new one is blue.

<figure data-figure="one-more-number"></figure>

Each run now costs one addition, so this is O(n²) time and O(1) space. Five billion runs are still too many. We need to settle many runs with one look.

## Count earlier totals by parity

Look at the top row of that grid: 2, 3, 7, 10. It is the running total from the front of the list, and every other row can be worked out from it. The run `4, 3` ends at 10 and starts just after 3, so its total is 10 − 3 = 7.

So every run is one running total minus an earlier one. We only ask whether the result is odd. Odd minus even is odd, and so is even minus odd. Two of the same kind always give an even number.

So a run is odd exactly when the running totals before it and at its end differ in parity, one odd and one even. We don't need the totals themselves. For each number:

1. Work out whether the running total is now odd or even.
2. Add the count of earlier totals of the other kind to the answer.
3. Count this total under its own kind.

The picture below runs this on the same list. The grid's labels are now 0 for an even total and 1 for an odd one. Watch the counters: one number read from them settles a whole column.

<figure data-figure="opposite-parity"></figure>

A running total from the front is called a prefix sum.

### Why nothing is missed

Every run has one end, and one total just before its start. When we reach that end, the earlier total is already in a counter. So each run is judged once, at its end.

### The empty total

A run that starts at the first number has nothing before it. The total there is 0, which is even, so the even counter starts at one. The picture below starts it at zero, and finds four runs where the answer is six.

<figure data-figure="no-empty-total"></figure>

On the test `[1, 2]`, the same mistake returns 0. The answer is 2.

### Cost

Each number costs a few steps, so this is O(n) time. We store two counters, one parity and the answer, so it is O(1) space.

A list of 100,000 ones has about 2.5 billion odd runs, past a signed 32-bit integer. In C++ and Java, keep the answer in a 64-bit type and reduce it modulo 1000000007 at each step.
