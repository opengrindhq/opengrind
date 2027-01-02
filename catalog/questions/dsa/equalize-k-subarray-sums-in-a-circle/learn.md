## Pattern

Turn a rule about windows into a rule about pairs of positions, split the positions into groups, then move each group to its median.

## Key insight

Sliding a window one place swaps one value for the one `k` places later, so those two must end up equal. That links positions into `gcd(n, k)` separate groups. Each group is cheapest to fix at its middle value, because that value lies between every pair of ends.

## Questions that lead there

1. Show `question`. Where does the blue window go after the last position?
2. Show `one-slide` up to the first window, then the slide. Which values are in both windows? Which one leaves, and which one enters?
3. So when are the two sums equal? Show what must match.
4. That holds for every slide. Start at position 0 and keep jumping 4 places. Where do you land? Show `follow-jumps`, then step through it.
5. Could a change in the blue group ever help the orange one?
6. Now take one group: 5, 6 and 9. They must become one value. Which values would you try, and what does each cost? Show `try-targets`, then step through it.
7. How many steps is that if one group holds 100,000 values?
8. Look at 5 and 9 only. If the target is somewhere between them, what do the two pay together? What if it is outside?
9. Which value is between the ends of every such pair? Show `pay-to-middle`, then step through it.
10. Jumps of 4 round 6 positions gave 2 groups. How can you get that 2 without walking?

## Traps

- **Using the average.** Ask: "What does one very large value do to the average, and who pays for it?" Let them run `mean-trap`, where the average costs 12 and the answer is 9.
- **Making k groups.** Ask: "When a jump passes the end, where does it land?" Let them run `wrapping-fours`, where making k groups gives 8 and the answer is 11. `rising-eight` catches it too.
- **Taking the middle without sorting.** Ask which list the middle belongs to. Let them run `single-element-windows`, where the middle position holds 2 and costs 11, not 7.
- **A 32-bit total.** In Java or C++, ask how big the sum can get. Let them run `ones-and-big`.

## Prerequisites

- Wrapping an index round an array with the remainder.
- The greatest common divisor of two numbers.
- Sorting a list.
