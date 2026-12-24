## Write the row out

The rule is easy to follow, but the direction flips on every pass. That makes it hard to see which number will last.

So start by doing exactly what the question says. Write the numbers from 1 to `n`, make a pass, and keep what stays. A pass from the left keeps the second number, the fourth, and so on. A pass from the right does the same, counting from the other end.

The picture below runs this on `n = 10`, one pass at a time. Watch how the numbers that stay are spaced.

<figure data-figure="every-pass"></figure>

Each pass halves the row, so the work is 10 + 5 + 2, always less than `2n`. That is O(n) time. The row itself takes O(n) space. For a billion numbers, the row is far too long to write out.

## Track the first number and the gap

Look at the rows in that picture again. After every pass, the numbers left are evenly spaced. Taking every other number from an evenly spaced row leaves another one, with twice the gap.

So three values describe the whole row: its first number, the gap between neighbours, and how many are left. We never need the row itself.

A pass changes them like this:

- **How many are left** is halved, rounding down.
- **The gap** doubles.
- **The first number** moves one gap along if the pass removes it. Otherwise it stays.

So when does a pass remove the first number? A pass from the left starts there, so it always does. A pass from the right starts at the other end and goes out, stays, out, stays. Its first, third and fifth turns are all "out". It reaches the first number on its last turn, so an odd count removes it.

The picture below makes the same passes on `n = 10`. In the second pass 5 numbers are left, so the first one goes.

<figure data-figure="first-and-gap"></figure>

Now run it on `n = 9`. The second pass meets 4 numbers, an even count, so the last turn is "stays". The green number doesn't move.

<figure data-figure="first-stays"></figure>

### Why it is correct

The three values say exactly which numbers are in the row, before and after every pass. When one number is left, it is the first number, so that value is the answer.

The usual slip is to move the first number on every pass. On `n = 4`, the left pass leaves 2 and 4. The right pass removes 4 and stops, so the answer is 2. Moving anyway gives 4.

Turning the test around is the other slip. On `n = 14` the right pass meets 7 numbers and must move the first one. Moving on an even count instead returns 6, and the answer is 8.

### Cost

Halving `n` down to 1 takes about log₂ `n` passes, which is 29 for a billion. Each pass is a few sums, so this is O(log n) time. Only the three values and the direction are stored, so it is O(1) space.
