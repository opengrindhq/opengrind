## Pattern

Closed-form sums, then Euclid's algorithm for the greatest common divisor.

## Key insight

The odd sum is a square of `n` rows of `n`. The even sum is the same square plus one more column of `n`. That column divides both, so the gcd is `n`.

## Questions that lead there

1. Show `question`. What are the two sums here, and what is the largest number that divides both?
2. How would you get the i-th odd number and the i-th even number inside one loop?
3. Show `add-up`, then step through it. What shape does the odd sum make after each step? What about the even sum?
4. After `n` steps, how many rows and columns does each shape have? So what is each sum, without a loop?
5. If a number divides both `a` and `b`, does it divide the remainder of `a ÷ b`? What does that let you do with the pair?
6. Take the square out of the rectangle. What is left? Show `shrink-pair`, then step through it.
7. Why does the leftover column always fit the square exactly?
8. So what does the function return for any `n`? Can you prove it without running the loop?

## Traps

- **Starting the odd numbers at 0.** Ask: "What does your loop add first?" Let them run `odd-sum-trap`: the wrong sum gives 10, not 5. The three examples all pass, because `n` is even in each.
- **Adding the odd and even numbers up to `n`.** The task wants `n` of each. Let them run `example-1`: it gives 1, not 2.
- **32-bit sums in C++ or Java.** Ask how large the sums get when `n` is a million. Let them run `limit-max`.
- **Returning `b` when the loop ends.** It is always 0 by then. Ask which of the two still holds a divisor.

## Prerequisites

- Loops and running sums.
- The remainder operator, `%`.
- What a greatest common divisor is.
