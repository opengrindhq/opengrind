## Remove one digit per round

The largest digit looks like the one to remove, but where a digit stands matters more than how large it is. The picture below removes the largest digit of 2315 and compares the result with the right answer.

<figure data-figure="largest-goes"></figure>

Two numbers of the same length are decided at the first place where they differ. So we want a smaller digit as far forward as possible.

When a digit goes, the next one moves into its place. That helps only where the next digit is smaller. So read from the front to the first digit that is bigger than the next one, and remove it. If there is no such digit, the digits never go down, and we remove the last one.

Do this `k` times, then drop the zeros in front. The picture below walks the fourth example. The shaded digits are the ones each round had to read.

<figure data-figure="rounds"></figure>

Each round starts again from the front, though it already knows those digits. One round can read all `n` digits, so the time is O(n × k). For 100,000 digits and 50,000 removals that can be billions of steps. The space is O(n) for the copy of the number.

## Monotonic stack

The digits a round has passed never go down. So nothing among them needs another look. When a new digit comes, we compare it only with the last digit we kept.

Keep the digits in a list. While removals are left and the last kept digit is bigger than the new one, take it off. Then add the new digit. The picture below does this on the same example. Watch 3 arrive: it takes off 8, then 7, and stops at 0.

<figure data-figure="one-pass"></figure>

We only touch the end of the list, so it is a stack. While removals are left, its digits never go down, which gives the technique its name: a monotonic stack.

Removals can also run out early, as in the first example. Then the rest of the digits join as they are.

<figure data-figure="removals-gone"></figure>

### Why it is correct

Suppose a removal is left, and the top is bigger than the new digit. Any plan that keeps the top has a bigger digit at that place. Spend one removal on the top now, instead of on some later digit. That puts a smaller digit there. Every place before it stays the same, so the number is smaller.

If the two digits are equal, taking one out gains nothing at that place, so we save the removal.

Three slips are easy to make:

- **Removals left at the end.** On `"123456"` with `k = 3`, no digit is ever taken off. Cut the last three to get 123.
- **Zeros in front.** On `"3001"` with `k = 1`, the kept digits are 001, and the answer is 1. If nothing is left, return 0.
- **Taking off only one digit.** On `"3992"` with `k = 2`, the 2 must take off both 9s. The answer is 32.

### Cost

Each digit is added once and taken off at most once. So the whole pass is O(n) time, even though one digit may take off many. The kept digits need O(n) space.
