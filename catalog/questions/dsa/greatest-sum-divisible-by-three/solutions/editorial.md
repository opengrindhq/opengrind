## Try every subset

We want the biggest sum, but the biggest sum may not divide by three. Then some numbers must go, and it isn't clear which.

The simplest way is to try every choice. Each number is taken or left out. Add up each choice, and keep the largest sum that leaves nothing over when divided by three.

The picture below does this for the first example. Red rows leave something over, so they don't count.

<figure data-figure="every-subset"></figure>

This is correct, because no choice is skipped. Taking nothing counts too, so the answer is at least 0.

But each extra number doubles the choices. With `n` numbers there are 2ⁿ of them, and each takes up to `n` additions. That is O(n · 2ⁿ) time, which is far too slow for 40,000 numbers. The choice being added up takes O(n) space.

## Best sum for each remainder

In that list, many choices leave the same remainder. Do we need to keep them all?

Take the numbers `[5, 8, 100, 2]`. The choice 5 and the choice 8 both leave 2. The picture below adds the same later numbers to each.

<figure data-figure="same-remainder"></figure>

Both sums always move to the same remainder, and the larger one stays ahead. So the smaller one can be forgotten. **For each remainder, only the largest sum is worth keeping.** Dividing by three leaves 0, 1 or 2, so that is three sums, however long the list is.

Now go through the numbers one at a time. Leaving a number out keeps the three sums as they are. Taking it adds it to each of them, and each new sum lands on some remainder. Keep it there only if it is larger than the sum already held.

Before the first number, the only sum is 0, from choosing nothing. No choice leaves 1 or 2 yet, so those two start at −∞.

The picture below runs this on the same four numbers. Watch 8 replace 5, and later watch 113 hold off 110.

<figure data-figure="records"></figure>

The answer is the sum that leaves 0, which is 108. This is dynamic programming: each step needs only the answers of the step before.

### Why it's correct

After each number, the three sums are the largest possible for the numbers so far. Any choice either leaves the new number out, so its sum was covered before, or takes it. If it takes it, the rest of the choice should be the largest sum with its remainder, and that is the one we kept.

Three slips break this:

- **Starting all three sums at 0.** That claims that choosing nothing can leave 1 or 2. On `[10]` the code then returns 10, but the answer is 0.
- **Reading and writing the same three sums.** One number can then be added twice or more. On `[7]` the code returns 21. So read from a copy made before the number.
- **Fixing the total by dropping one number.** In `[5, 8, 100, 2]` the total is 115, which leaves 1. Dropping the one number that leaves 1 costs 100. Dropping 5 and 2 costs only 7.

### Cost

Each number takes at most three additions and three comparisons, so the time is O(n). Only three sums and their copy are stored, so the space is O(1).
