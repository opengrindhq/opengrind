## Pattern

Build the candidates. When the numbers you want are rare and have a simple shape, make each one instead of searching the range.

## Key insight

A number with exactly two zeros is all ones with two digits cleared below the leading one. Up to 10^9 there are only a few thousand of them.

## Questions that lead there

1. Show `question`. Which of these numbers have exactly two zeros? Read the forms under the boxes.
2. How would you count them with no cleverness at all? Show `check-each`, then step through it.
3. How many numbers would that check for a range from 1 to 10^9?
4. Look at the green rows again. How common are they?
5. What is the largest number with five binary digits? Show `five-digits` with only the five ones.
6. To get exactly two zeros, what must happen to those ones? Is there a digit you can't touch? Now show the digit that stays.
7. How many ways are there to choose the two? Show every way to clear two.
8. What does clearing one digit do to the number's value?
9. Which lengths do you need to try? What is the shortest, and when can you stop?
10. Once a number is built, what is left to check? Show `build`, then step through it.
11. Could any number be missed, or built twice?

## Traps

- **Clearing the leading one.** Ask: "How many digits does your number have now?" Let them run `gap-29-38`. The range holds no answer, and the mistake returns 2.
- **Leaving out the top of the range.** Ask what happens when `low` and `high` are the same number. Let them run `single-hit`.
- **Choosing the same digit twice.** Taking 1 away twice from `111` gives `101`, which has one zero. Let them run `lone-one-zero`.
- **Counting leading zeros.** In a fixed 32-digit form every small number has many more zeros. Let them run `example-1`, where that mistake returns 0.

## Prerequisites

- Reading a number in binary, and what each digit is worth.
- Nested loops that visit every pair once.
