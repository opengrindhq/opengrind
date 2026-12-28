## Pattern

Work out which totals a set of numbers can ever make, then check the target against that rule instead of searching for the picks.

## Key insight

Swapping a number for what is left after cutting it by another keeps every total the same. So the whole list shrinks to one number, and the totals are its multiples. The list is good exactly when that number is 1.

## Questions that lead there

1. Show `question`. How can picks of -2 and 1 turn 4 and 9 into 1?
2. The picks have no limit. How could you turn them into single moves that add or take away one number?
3. In which order should the moves go, so the total stays small?
4. Show `every-total`, then step through it. What do you notice about the totals at the end?
5. How many totals could that search visit when the numbers go up to a billion?
6. Take 6 and 9. Is 3 a total you can make? If you had 6 and 3, could you make 9 again?
7. So what happens to the set of totals when 9 is swapped for 3? Show `swap`, then step through it.
8. When one number is left, which totals can it make?
9. What can a new number do to the gap between totals? Can the gap ever grow? Show `spacing`, then step through it.
10. Must two of the numbers be able to make 1 by themselves? Show `pairs-only`, then step through it.

## Traps

- **Checking pairs only.** Ask: "Every pair shares something. Do all three share the same thing?" Let them run `no-coprime-pair`.
- **Giving up as soon as the running value isn't 1.** A later number can still shrink it. Ask: "After two numbers the gap is 3. Can the third one change that?" Let them run `example-4`.
- **Starting the running value at 1.** Nothing can shrink below 1, so every array looks good. Ask: "What does 1 already divide?" Let them run `example-2`.
- **Forgetting negative picks.** With picks of zero or more, only a list that holds a 1 works. Ask: "Can you take a number away?" Let them run `example-1`.

## Prerequisites

- Division with a remainder: how many whole pieces fit, and what is left over.
- Multiples and divisors of a number.
- Breadth-first search with a set of visited values, for the first approach.
