## Pattern

A running total from the front of the list, and a map from each remainder to the first position where it appeared.

## Key insight

A run's sum is the total at its end minus the total just before it. When both totals leave the same remainder after dividing by `k`, the remainders cancel, so the sum is a multiple of `k`. So one question judges every run that ends here: did this remainder first appear at least two places back?

## Questions that lead there

1. Show `question`. Can you find two or more neighbours whose sum is a multiple of 3? Which multiple is it?
2. How would you check them all with no cleverness? Show `every-run`, then step through it.
3. In that picture, why doesn't the 6 on its own count?
4. How many runs is that for 100,000 numbers, when none is good?
5. Keep one total from the front of 5, 6, 2, 3, 1. What is it after each number?
6. The total at the end is 17, and before the 6 it was 5. What does the run 6, 2, 3, 1 sum to?
7. What do 17 and 5 each leave after dividing by 6? What happens to those leftovers when you subtract?
8. So what would you write down at each number, and what would you look up? Show `matching-remainders`, then step through it.
9. Remainder 5 comes back one place later. Why is that not enough?
10. When a remainder comes back, should the table keep the first position or the new one?
11. What about a run that starts at the first number? What must the table hold before we begin? Show `run-from-front`, then step through it.

## Traps

- **Counting a single number.** Ask: "The remainder came back one place later. How many numbers were added?" Let them run `single-value-trap`.
- **Checking only pairs of neighbours.** Ask: "Could three numbers work where no two do?" Let them run `whole-run-trap`.
- **Leaving out the empty start.** Ask what the table holds before the first number. Let them run `zero-pair`, then show the last picture.
- **Moving a remainder to its latest position.** Ask: "If every total leaves the same remainder, how far back is the match?" Let them run `example-1`.

## Prerequisites

- Arrays and a single pass over them.
- The remainder after a division.
- A hash map from a key to a position.
