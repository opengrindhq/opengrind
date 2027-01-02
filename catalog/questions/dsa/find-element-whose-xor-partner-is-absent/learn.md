## Pattern

Put everything in a hash set first, then ask it one membership question per element.

## Key insight

Each number has exactly one possible partner, so there is one value to look for. With every number already in a set, one lookup says whether it is there.

## Questions that lead there

1. Show `question`. What is the partner of 4, and is it in the list?
2. Show `flip`. Which digits does XOR with `k` change? What happens if you do it twice?
3. So if 7 is the partner of 4, what is the partner of 7? Can a number be its own partner?
4. With no cleverness, how would you check whether a partner is in the list? Show `scan`, then step through it.
5. How many comparisons could that take for 100,000 numbers?
6. Every row of that grid answers the same kind of question. What could you build once to answer it in one step?
7. When must it be complete: before the first question, or can you fill it as you go?
8. Show `lookup`, then step through it. At the last step, why can we be sure 10 is nowhere in the list?

## Traps

- **Filling the set while checking.** The first number always looks alone, because nothing else is in the set yet. Let them run `example-1`: it returns 4, not 9.
- **Adding k in place of XOR.** Ask: "What is 5 XOR 3, and what is 5 plus 3?" Let them run `plus-trap`.
- **Returning the partner.** The missing value is 10, but the question asks for the number that misses it. Let them run `example-1`: the answer is 9.

## Prerequisites

- XOR on binary digits.
- A hash set: adding a value and checking for one both take constant time on average.
