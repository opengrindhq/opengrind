## Two cases on the first element

Leaving a number out saves its value, but then both its neighbours must be picked. In a ring that chain of effects comes back to where it started.

The plain way is to try every set of numbers, keep the sets that cover every pair, and take the smallest total. That is correct, but n numbers make 2^n sets. At 200,000 numbers it never finishes.

### Start with a straight line

Suppose the last and first numbers were not neighbours. Then we could walk the line once and keep two totals at each number:

- `pick`: the smallest total so far if this number is picked.
- `leave`: the smallest total so far if it is left out.

If we pick a number, the one before it is free. So we add the number to the smaller of the two old totals. If we leave it out, the one before it must be picked. So the old `pick` carries over.

The picture below runs this on the first example. Watch which numbers the smallest total leaves out.

<figure data-figure="line-trap"></figure>

The line's best total is 3, but it leaves out both ends. In the ring they are neighbours, so their pair is not covered.

### Settle the first number

The trouble is that by the time we reach the last number, the two totals have forgotten what happened to the first. So settle the first number before the walk. It is either picked or left out, and each choice turns the ring into a line.

<figure data-figure="split"></figure>

If the first number is picked, both its pairs are covered. The other numbers form a line, and its ends may be picked or left out. The case costs `nums[0]` plus the line's best total.

If it is left out, both its neighbours must be picked. They are the two ends of the same line. To force the first end, start its `leave` at infinity, so that it is never the smaller total. To force the last end, take `pick` as the result and ignore `leave`.

The picture below walks both lines on the same numbers. In the second one, watch the infinity at the start and the total ruled out at the end.

<figure data-figure="two-lines"></figure>

Picking the first number costs 4 + 3 = 7. Leaving it out costs 6, from 1, 2 and 3. The answer is 6.

Keeping a few totals per item and building each from the ones before it is called dynamic programming.

### Why it is correct

Every allowed choice either picks the first number or leaves it out, so it belongs to one of the two lines. Each line covers its own pairs, and its end rules cover the two pairs that touch the first number. So each result is allowed in the ring, and the smaller one is the best.

### The traps

Forcing only the first end is the easy slip. On `[5, 0, 5]` with the first 5 left out, the walk could then leave out the last 5 too. It would return 0, but the answer is 5.

Picking the smaller number of every pair covers everything, but it picks too much. On `[1, 2, 3, 4, 5, 6, 7, 8]` it picks 1 to 7, for 28. Picking 1, 3, 5 and 7 is enough, for 16.

With two numbers, the line holds one number, which is both of its ends. The loop never runs, and both cases still work.

### The cost

Each walk reads the other n − 1 numbers once, and there are two walks. That is O(n) time. Each walk keeps only two totals, so the space is O(1).
