## Pattern

Work out which values a set of moves can ever produce, then test the target against that rule instead of simulating.

## Key insight

Filling and emptying only ever move the total between multiples of the largest number that divides both jugs. One simple routine reaches all of those multiples up to both jugs full, so two checks decide the answer.

## Questions that lead there

1. Show `question`. After any one move, what do you know about at least one of the jugs?
2. With no cleverness at all, how would you find every amount the jugs can hold? Show `every-pair`, then step through it.
3. Which boxes of the grid are never reached, and why?
4. Look at the totals the search met. What do they have in common?
5. Which moves change the total, and by how much? Does pouring change it?
6. Say jug x is filled whenever it is empty, and jug y is emptied whenever it is full. Which totals come up? Show `all-totals`, then step through it.
7. Why can the total never land between two of the blue ones?
8. So what are the two things to check about the target?
9. How would you find the spacing for two large jugs? Show `spacing`, then step through it.

## Traps

- **Checking only that the target fits.** Ask: "Can jugs of 4 and 6 ever hold an odd total?" Let them run `gcd-trap`.
- **Checking only the common factor.** Ask: "What is the most the two jugs hold together?" Let them run `over-capacity`.
- **Taking the larger jug as the limit.** Ask: "Must the target fit in one jug?" Let them run `min-both-full`.
- **Using `x % y` as the spacing.** One remainder is not always the last one. Ask: "For jugs of 6 and 9, what is 6 % 9, and is 15 a multiple of it?" Let them run `common-factor`.

## Prerequisites

- Remainders: what `a % b` gives, and when it is 0.
- Breadth-first search with a queue and a set of seen states, for the first approach.
