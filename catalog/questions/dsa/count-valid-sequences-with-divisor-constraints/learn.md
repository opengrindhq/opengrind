## Pattern

Find the positions whose choices don't affect each other, count each group alone, and multiply.

## Key insight

A position with two or more different primes in it is decided by smaller positions. Only the powers of primes have choices. Each prime's powers form a run of their own, and a value at the top of a run fixes everything below it.

## Questions that lead there

1. Show `question`. Position 2 and position 4 are both unknown. If you pick a value for position 4, what happens to position 2?
2. How would you count the lists with no cleverness at all? Show `tries`, then step through it. At position 4, how many of its four values fit each time, and why?
3. Twelve unknown entries give 27,720 nice lists. What would you rather do than visit each one?
4. Show `forced` up to its first stage. What does each value of position 6 leave for positions 2 and 3? Do any two columns match?
5. Show the rest of `forced`. Once positions 2 and 3 are filled, how many choices has position 6? What about 12, or 15?
6. So which positions still have a choice? Does a value at position 4 limit position 3, or position 5?
7. If position 6 is fixed, does it still matter? Show `fixed-entries`, then step through it. What if two entries ask one position for different values?
8. Show `runs`, then step through it. Why is the row for position 8 the row for position 4 written twice? What does a forced value do to its row?
9. Why do we count only the last row of a run, and then multiply?

## Traps

- **Multiplying the choices at every position.** Ask what position 4 does to position 2. Let them run `all-free-four`: it gives 24, not 12.
- **Skipping a fixed entry at a position like 6.** It has no choice, but it still limits 2 and 3. Let them run `conflicting-multiples`: it gives 30, not 0.
- **Allowing a value equal to its position.** A number divided by itself leaves 0. Let them run `value-equals-position`: it gives 1, not 0.

## Prerequisites

- Remainders, and what it means for one number to divide another.
- Finding the primes up to N.
- Multiplying counts of independent choices.
