## Follow the rule, one operation at a time

Counting is easy. The catch is that one number may be taken away thousands of times. Start with the plain way: follow the rule and count.

While both numbers are above 0, take the smaller away from the larger and add 1 to the count. When the numbers are equal, take `num2` from `num1`. If either number starts at 0, the loop never begins and the count stays 0.

The picture below runs this on 7 and 2. Each number is a row of cells, and each operation crosses cells off the end of one row.

<figure data-figure="one-at-a-time"></figure>

It is correct, because it is the rule itself. It always ends: each operation lowers the sum of the two numbers by at least 1. So the time is O(num1 + num2), and the space is O(1).

How slow can it get? The pair 100,000 and 1 needs 100,000 operations, the most these limits allow. That is fast enough here. With numbers in the billions, it could be far too slow.

## Count each run at once

Look at the first three operations again. Each takes the same 2 from `num1`, because `num2` hasn't changed. We can count that whole run without doing it.

The question is only how many times the smaller number fits into the larger. That is a division: 2 fits into 7 three times. The part of 7 left over is 1, called the remainder. Add 3 to the count and carry on with the pair 1 and 2.

In the picture below, each step is one round: one division that counts a whole run. Watch the count jump by the number of coloured blocks.

<figure data-figure="run-at-once"></figure>

### Why no operation is missed

The remainder is always less than the smaller number, or that number would fit once more. So the run ends exactly where the rule would start cutting the other number. The next round begins there.

One detail differs. The rule finishes 1 and 1 by emptying `num1`, while the last round here empties `num2`. The count is the same, because equal numbers always need exactly one more operation.

### The slip to avoid

A round is not an operation. The picture below makes the same two divisions but adds 1 for each.

<figure data-figure="round-as-one"></figure>

It returns 2, not 5. On 10 and 1 it is further out: it returns 1, but the answer is 10.

### Cost

Each round replaces the larger number with a remainder less than half its size. If the smaller number is at most half, the remainder is below it. If it is more than half, it fits once, and less than half is left.

So the numbers shrink fast. The pair 100,000 and 1 takes one round, and no pair within these limits takes more than 23. The time is O(log(min(num1, num2))), and the space is O(1). Dividing with remainders until one number is 0 is known as the Euclidean algorithm.
