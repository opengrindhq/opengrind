## Pattern

Carry a small state through one pass. Each new bit updates the state, so the earlier bits are never read again.

## Key insight

A new bit doubles the value and is added to it. Doubled fives are still fives, so they never change the next remainder. The old remainder and the new bit are enough to find the new remainder, and the prefix is divisible by 5 when it is 0.

## Questions that lead there

1. Show `question`. What number does each row spell, and which are divisible by 5?
2. How would you answer it directly for every position? Show `rebuild`, then step through it.
3. Which bits did the last step read again? How many reads is that for 100,000 bits?
4. The value is 6 and a new bit 0 arrives on the right. What is the new value, and why?
5. Take 6 as one five and 1 left over. After doubling, how many fives are there, and what is left over?
6. Did the fives have any say in what was left over? So what do you need to carry to the next bit?
7. What should it be before the first bit, and why?
8. Show `update`, then step through it. Before each step, ask what the board will hold and whether a five comes out.
9. Compare its remainders with those in `rebuild`. Why must they be the same?

## Traps

- **The newest bit alone.** Ask what the earlier bits add to the value. Let them run `lone-bits`, then put up the picture titled "Judging a prefix by its newest bit".
- **A 32-bit integer for the whole value.** Ask what happens when a prefix is longer than the integer holds. Let them run `thirty-three-bits`.
- **Starting at 1.** Ask what the value is before any bit has been read. Let them run `one-zero`.
- **Doubling without adding the bit.** Ask what the first 1 does to a remainder of 0. Let them run `one-one`.
- **Staying true after the first true.** Ask whether a prefix divisible by 5 keeps the next one divisible. Let them run `mixed-short`.

## Prerequisites

- Binary numbers, and why a bit added on the right doubles the value.
- Remainders: what is left over after dividing, and the `%` operator.
