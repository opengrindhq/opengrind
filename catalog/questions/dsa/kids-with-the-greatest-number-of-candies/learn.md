## Pattern

Compare every item with one target, the largest value in the list, found in a pass of its own.

## Key insight

Reaching the largest count means reaching every count. So find it once, and each kid needs one addition and one comparison. A tie counts as true.

## Questions that lead there

1. Show `question`. Give kid 0 both spare candies. How many do they hold, and who still holds more?
2. How would you check one kid with no cleverness at all? How many comparisons is that for every kid?
3. If a kid passes the kid holding 5, do you still need to check the kid holding 3?
4. So which single count decides the answer?
5. Does that count change when you move on to the next kid? Why not?
6. How do you find it in one pass? Show `find-largest`, then step through it.
7. Show `mark-each`. Before each step, ask: will this pile reach the green level?
8. Stop at the last kid, who ends exactly on the level. True or false, and why?
9. The kid with the most is compared with their own old count. Can that ever go wrong?

## Traps

- **Marking a tie false.** Ask: "If two kids both hold 4, does anyone hold more than either of them?" Let them run `exact-tie`.
- **Only the kids already in front.** Ask whether a kid who is just behind can catch up. Let them run `extra-wins`.
- **Adding the spare candies to the largest count.** Ask which pile the candies go on. Let them run `example-1`.
- **Keeping the candies on the pile.** Each kid is judged alone, so the counts must not change. Let them run `example-4`.

## Prerequisites

- Finding the largest value in a list.
- The difference between "more than" and "at least".
