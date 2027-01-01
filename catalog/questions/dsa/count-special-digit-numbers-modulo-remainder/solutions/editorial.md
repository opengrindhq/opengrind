## Write out every allowed number

Following the digit rule is easy. The hard part is how many numbers follow it. Each position takes 4 to 6 digits, so every extra position multiplies the count.

Start with the direct way. Build the numbers one digit at a time, using only allowed digits. Then divide each finished number by `e` and count the ones that leave `f`.

The picture below does this for the third example: two digits, divided by 7, remainder 0. Each step fills one row, for one first digit. Watch for the two orange rows.

<figure data-figure="every-number"></figure>

Only 42 and 63 leave 0, so the answer is 2. No allowed number is skipped, so the count is right.

But ten digits already give almost 10 million numbers, and `d` goes up to 2000. At most 6 digits fit at each position, so the time is O(6^d). Storing the numbers takes O(6^d) space too.

## Count by remainder, one position at a time

Look at the orange rows again. First digits 1 and 8 both leave 1 when divided by 7. Write the same digit after each, and the results still leave the same remainder: 12 and 82 both leave 5.

So the whole number doesn't matter, only its remainder. Writing digit `c` after a number that leaves `r` gives one that leaves `(r * 10 + c) % e`. That sum never needs the number itself.

**All numbers that leave the same remainder can be extended together.** Keep one count for each remainder, from 0 to `e - 1`. At each position, take each remainder with a count and try every allowed digit. Add its count to the remainder each digit leads to.

The picture below counts the same example. Each step takes the purple box and adds its count to the blue boxes. Watch box 1: it holds 2, for the first digits 1 and 8, and both move at once.

<figure data-figure="by-remainder"></figure>

After the last position, box `f` holds the answer. This is called digit dynamic programming: one row of counts per position, each built from the row before.

### Why it counts each number once

A number is built by one path only: its first digit, then its second, and so on. Each digit moves it to exactly one box. So after every position, each number written so far is counted in one box, the one for its remainder.

Nothing is written at the start. That is one empty start with value 0, so box 0 begins at 1.

Two slips break this:

- **Letting position 1 take 0.** With `d = 1, e = 1, f = 0` that returns 6. The answer is 5.
- **Adding into the row you are reading.** A count that just arrived would be extended again at the same position. So keep the old row apart from the new one. The third example catches this slip.

To tell which positions are prime, mark them once before the loop with a sieve, which crosses out the multiples of each prime. Reduce each count modulo `10^9 + 7` as you add.

### Cost

There are `d` positions, `e` remainders, and at most 6 digits for each. That is O(d · e) time, about 1.2 million additions at the limits. The sieve is smaller than that. Two rows of `e` counts and the `d` marks for prime positions take O(d + e) space.
