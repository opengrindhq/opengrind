## Pattern

Try every pair, and use the greatest common divisor to keep one form of each value.

## Key insight

A fraction can shrink exactly when some number above 1 divides both its numerator and its denominator. So the two numbers alone decide whether to keep it, with no look at the list.

## Questions that lead there

1. Show `question`. Why is one fraction orange?
2. How would you produce every fraction below 1 with a denominator up to `n`, repeats included?
3. What do the two numbers in 2/4 have in common that the two in 3/4 don't?
4. Can you decide about a fraction without looking at the list so far? Show `each-pair`, then step through it.
5. What would go wrong if we only checked that both numbers are even? Show `even-only`, then step through it.
6. Which one number tells you about every shared factor at once?
7. Every skipped fraction has a smallest form. Why must it be in an earlier row? Show `by-row`, then step through it.
8. Can two kept fractions ever be equal?
9. How many pairs are there for n = 100, and what does each one cost?

## Traps

- **Keeping every pair.** Ask what 2/4 is worth. Let them run `four-doubled`.
- **Testing only for the factor 2.** Ask what divides both numbers of 3/6. Let them run `six-trap`.
- **Skipping only when the numerator divides the denominator.** 4 doesn't divide 6, yet 4/6 is 2/3. Let them run `six-trap`.
- **Letting the numerator run up to n.** Ask whether 3/2 is below 1. Let them run `three`.
- **Starting at denominator 1 with a numerator of 1.** Ask what 1/1 is worth. Let them run `example-1`.

## Prerequisites

- Nested loops, where the inner limit depends on the outer variable.
- What it means for one number to divide another.
- Euclid's method, or a library function for it.
