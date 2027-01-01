## Try every order

One order of the numbers makes one long number. We want the smallest order that `k` divides, but nothing about a number tells us where it must go.

The simplest way is to try every order, from the smallest to the largest. The first one that works is the answer.

We never need the long number itself, only its remainder when divided by `k`. Joining 12 after some digits moves them two places left, so the number becomes `digits × 100 + 12`. The new remainder follows from the old one: `(rem × 100 + 12) % k`. Each number multiplies by 10 once for each of its own digits.

The picture below runs this on the fourth example, with `k = 7`. Watch the remainder after two numbers, and the pink row.

<figure data-figure="every-order"></figure>

Ten numbers have 3,628,800 orders. Trying them all takes O(n! × n) time and O(n) space.

## Feasibility table over placed numbers

In that picture, 1, 8 and 8, 1 both left remainder 4, with only 12 still to come. From there they can only end the same way.

So how we got here doesn't matter. Two facts decide whether we can finish: **which numbers are placed, and the remainder they leave.** Ten numbers have only 1,024 sets of placed numbers, and there are at most 100 remainders.

Make a table with one box for each pair. A box answers one question: can the numbers still left end on remainder 0?

Fill it backward. With every number placed, only remainder 0 is a finish. A box with fewer numbers placed can finish if joining one more number lands in a box that can. That box has one more number placed, so it is already filled.

The picture below fills the table, one set of placed numbers in each row. Watch where each green box lands.

<figure data-figure="can-finish"></figure>

This is dynamic programming over sets, often called bitmask DP. The code keeps each set as a whole number, a bitmask, with one bit for each number in the list.

### Build the smallest order

The table says whether an order exists, but not which one. To find it, start with nothing placed and remainder 0. At each place, try the numbers from smallest to largest, and take the first that lands in a box that can finish.

<figure data-figure="smallest-first"></figure>

### Why it is the smallest

Orders are compared one number at a time, so an earlier place always matters more than a later one. At each place, every smaller number left was refused because nothing after it could work. The number we take can always be finished, so we never have to go back.

Checking only the sorted order is not enough. On `nums = [6, 1, 2]` with `k = 4`, the sorted order makes 126, which fails. But 2, 1, 6 makes 216, and that works.

Always multiplying by 10 is another trap. A number with two digits needs 100. On the numbers 1 to 10 with `k = 11`, that mistake puts 8 where 7 belongs.

### Cost

There are 2^n sets and `k` remainders, and each box tries at most `n` numbers. That is O(2^n × n × k) time, about a million steps at the limits. The table takes O(2^n × k) space. Building the order adds only O(n²) steps.
