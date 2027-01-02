## Find the last digit first

The digits we must add are not the ones we see. The number 29 shows a 2 and a 9, but in base 3 it is `1002`, and those digits add up to 3.

The direct way writes the digits from the front. List the places 1, 3, 9, 27, until the next one is larger than 29. Then go back down. At each place, take as many as fit, and that count is the digit. This is correct, and it is fast: one pass up the places and one pass down, O(log n) time. But we must find the largest place before we know a single digit.

### Start at the other end

Think of the number as dots, and make full packs of `k`. In base `k`, every place except the last is worth a full number of packs. **So the dots left over must be the last digit.** There are always fewer than `k` of them, so they fit in one digit.

The packs hold all the other digits. Now count packs in place of dots, and the question is the same with a smaller number. Pack again until nothing is left.

A sum doesn't care about order. So we add each digit when we find it, and we never write the number down.

The picture below runs this on 29 in base 3. Watch the packs grow while the left-over column collects the digits.

<figure data-figure="packs-of-k"></figure>

In code, what is left over is the remainder, `n % k`. The count of full packs is `n // k`, and it becomes the new `n`.

This saves the pass up the places. It doesn't change how the time grows, but the loop is shorter and harder to get wrong.

### Why it is correct

At each step, everything we count is either in a full pack or left over. What is left over is added once. The packs go on to the next step. So nothing is missed, and nothing is added twice.

The count gets smaller at every step, because `k` is at least 2. So it reaches 0, and the loop ends.

If `n` is less than `k`, no pack can be made, so `n` is its own only digit. That needs no extra code. In base 10 the digits are the ones you see, so 99 gives 18.

### Too few steps

It is tempting to take one step for each digit we see in `n`. The next picture tries that on 100 in base 2.

<figure data-figure="too-few-steps"></figure>

A smaller base needs more digits. The count tells us when to stop, and the look of `n` does not.

### Stopping too early

Another tempting loop packs only while the count is above `k`, then adds what remains as the first digit. The next picture tries it on 29 in base 3.

<figure data-figure="stops-at-the-base"></figure>

A count equal to `k` is one more full pack with nothing left over. The plainest case is 8 in base 8. That is `10`, so the answer is 1, but this loop gives 8.

### Cost

Each step divides the count by `k`, so there is one step for each digit in base `k`. That is O(log n) time. We keep only the count, one digit and the total, so the space is O(1). The longest case here, 100 in base 2, takes seven steps.
