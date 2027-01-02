## Pattern

Dynamic programming over prefixes: split a list into exactly k runs by choosing only where the last run starts.

## Key insight

Once the last part's start is fixed, the numbers before it are the same question on a shorter list with one part fewer. Save the best total for each prefix, and each box needs only one walk over the starts.

## Questions that lead there

1. Show `question`. What is the part `[7, 1]` worth? What is a part with one number worth?
2. With `k = 2`, how many places can the cut go? Show `every-cut`, then step through it.
3. How does the number of splits grow with 100 numbers and 50 parts?
4. Fix the last part as `[7, 1]`. What do you still need to know about the numbers before it?
5. Does the way those numbers are cut change what the last part is worth?
6. So what would you save, and for which prefixes and which numbers of parts?
7. Which starts can the last part have? Show `last-part`, then step through it.
8. When the start moves back by one number, what changes in the sum, the smallest and the largest?
9. Why does the last box keep 24 after trying the earliest start?
10. What should a box hold when no split is possible?

## Traps

- **One smallest and largest for the whole list.** Each part has its own. Ask what the two parts of `[1, 10, 1, 10]` are worth, then let them run `alternating-trap`.
- **Marking an impossible or empty box with 0.** Ask whether a real total can be below 0. Let them run `one-part-negative`.
- **Letting the last part be empty.** That allows too few parts. Let them run `falling`, where fewer parts would be worth more.
- **Not starting the smallest and largest afresh for each end.** Numbers from another part leak in. Let them run `tail-spike`.
- **Cutting at the widest gap.** A wide gap inside a part is worth keeping. `tail-spike` shows it: cutting between 100 and -100 loses.

## Prerequisites

- Keeping a running sum, smallest and largest.
- Solving a problem from saved answers to smaller ones.
