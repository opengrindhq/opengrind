## Keep the longest prefix, then fill the rest from a table

Counting up from `num` finds the answer, but it can take forever. `num` can have 200,000 digits, and the next match may be astronomically far away. We have to build the answer digit by digit.

### What the digits must supply

Break `t` into primes. A digit only holds the primes 2, 3, 5 and 7. If anything else is left of `t`, no digit product can ever work, and the answer is `-1`.

Otherwise we know how many twos, threes, fives and sevens the digits must hold. For `t = 120` that is three twos, one three and one five. Holding more is fine.

### Which numbers to try first

If `num` itself is zero-free and holds enough, return it. If not, the answer is larger. A larger number of the same length keeps some front digits of `num`, raises the next digit, and is then free to end in any way.

The picture below sorts those numbers for `num = 3987` by how many digits they keep.

<figure data-figure="order"></figure>

Every number that keeps more digits is smaller than every number that keeps fewer. So keep as much as possible, and raise the digit after it as little as possible. The first choice that can be finished gives the answer.

A `0` in `num` can't be kept. So nothing after the first `0` matters, and the longest part we can keep ends just before it.

### Can the rest be finished?

After a raised digit, some places are free, and some primes may still be missing. We need the fewest digits that supply them. If they fit in the free places, this choice works.

Fives and sevens are simple: only the digit 5 holds a five, and only 7 holds a seven. Each one missing takes a digit of its own. Twos and threes can share: 4, 6, 8 and 9 each hold two or more.

So make a table with a box for every count of missing twos and threes. To fill a box, try each digit that helps, joined to the box for what it leaves missing. Keep the shortest string, and the smallest one on a tie. Reusing smaller answers like this is called dynamic programming.

<figure data-figure="pack"></figure>

### The whole search

The picture below runs the search. Watch the last two columns: a choice works as soon as the digits needed fit in the places free.

<figure data-figure="search"></figure>

To finish, put the needed digits in ascending order at the end, and fill every spare place in front of them with a 1. The small digits then stand first, where they count most. Fives and sevens must be sorted in with the rest: leaving the 5 at the end gives 4165, not 4156.

### When nothing of the same length works

Sometimes no digit can go up, or no choice can be finished. Then every longer zero-free number is large enough, so take the shortest length that holds the needed digits.

<figure data-figure="longer"></figure>

That length is one more than `num`, or more when the needed digits don't fit. For `num = 21` and `t = 10^14`, the answer has 19 digits.

### Why it's correct

The choices are tried from the smallest numbers to the largest, so no smaller choice was skipped by mistake. Each one is rejected only when even the fewest digits don't fit.

Within the choice that works, the fewest digits leave the most 1s in front. Two fillings with the same count of 1s differ only in the needed digits, and the table kept the smallest of those.

### Cost

Reading `num` once counts the primes in every prefix, in O(n) time. The search tries at most nine digits at each place. The table has O(log² t) boxes, each built from strings of O(log t) digits. That is O(n + log³ t) time and O(n + log³ t) space. No `t` in range needs more than 20 digits, so the table's part is tiny.
