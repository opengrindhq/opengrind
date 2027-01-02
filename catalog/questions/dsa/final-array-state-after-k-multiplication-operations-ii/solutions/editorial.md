## Simulate every step with a heap

One step is easy: find the smallest number and multiply it. The trouble is `k`. It can be a billion, so we can't walk through the steps one by one.

Start with the direct way anyway, because its picture shows the way out. Each step asks for the smallest number. A **min-heap**, the usual way to build a priority queue, keeps its smallest item in front. Taking an item out or putting one in costs O(log n).

We store pairs of `(value, index)`. Pairs compare by value first and by index second, so a tie goes to the earlier number, as the rule asks. Each step takes the front pair out, multiplies its value, and puts it back.

The picture below runs the fourth example, `nums = [1, 5, 3]` with `k = 9` and `multiplier = 2`. Watch the blue cells in the grid.

<figure data-figure="all-steps"></figure>

After two uneven steps, the picks repeat: position 2, then 0, then 1, and again. That pattern is what the next approach uses.

### Where it goes wrong

**Taking the remainder too early.** The values grow quickly, so it is tempting to reduce each one by 10^9 + 7 as soon as it is multiplied. A large value then turns into a small remainder and is picked again. On `nums = [1, 1000]` with `k = 4` and a multiplier of 1,000,000, the last step goes to the wrong number.

<figure data-figure="early-remainder"></figure>

### Cost

There are `k` steps of O(log n) each, so the time is O(k log n). With `k` at a billion that is far too slow. The heap holds `n` pairs, so the space is O(n) numbers. Those numbers are kept at full size and soon pass 64 bits, so each step also gets slower.

## Simulate until the rounds settle, then count rounds

The picks repeat once the numbers are close enough together. Close enough means this: even the smallest number, multiplied once, is above the largest.

So first bring the small numbers up. Keep multiplying the smallest while the result is at most the largest number. These steps are ordinary steps of the task, in the right order, and we count them.

<figure data-figure="set-up"></figure>

Now any number we multiply lands above every number that hasn't been multiplied yet. It can't be the smallest again until all the others have had their turn. So the next `n` steps take each number exactly once, smallest first. Call that a round.

<figure data-figure="one-round"></figure>

After a round, every number is `multiplier` times what it was. The order is the same, and the smallest times the multiplier is still above the largest. So the next round goes exactly the same way.

There is no need to run the rounds. Divide the steps that are left by `n`. The quotient is the number of whole rounds, and every number gets that many multiplications. The remainder is a few extra steps, which go to the smallest numbers in order.

<figure data-figure="share-out"></figure>

Raising `multiplier` to a large power takes few steps too. Square it again and again, and reduce after each product. That is **fast exponentiation**. Reducing is safe here, because nothing is compared any more.

### Why it's correct

The set-up does the same steps the task does. After it, the order of picks is fixed, so counting gives each number the same multiplications as walking through the steps would.

Ties are why the set-up must go on when the result equals the largest. On `nums = [2, 4, 4]` with `k = 5` and `multiplier = 2`, the first 2 becomes 4 and ties with the others. Being earlier, it is picked again at once. Stopping before that step returns `[8, 16, 8]`, but the answer is `[16, 8, 8]`.

A multiplier of 1 is handled first. Nothing ever grows, so the set-up would run through all `k` steps.

### Cost

In the set-up, a number at least doubles each time it is multiplied and never passes the largest. So each number is multiplied at most 29 times, since 2^30 is above a billion. That gives O(n log(max) log n) time for the set-up. The powers take O(log k) each, so O(n log k) in all. The space is O(n) for the heap and the order.
