## Pattern

Counting numbers that follow a digit rule, done by walking the digits of the limit from the left, then removing a small set of exceptions.

## Key insight

Only five digits can appear, so most numbers are out before any check. Among the rest, the numbers that read the same upside down are few and easy to list, so count all the candidates and take those away.

## Questions that lead there

1. How many numbers are there up to a billion? What would checking each one cost?
2. Which digits can a confusing number contain? What does a 2 or a 7 do to a number?
3. How many numbers up to 10 use only those digits? Can you list them?
4. For a number that uses only those digits, when does its turned number match it exactly?
5. If you count the numbers with turnable digits, how would you count those of the same length as n without listing them?
6. Which numbers do you then take away, and how would you find them?

## Traps

- **Treating zero as unusable.** Ask whether the number ten can be turned. Let them run `one-thousand`.
- **Forgetting the longer symmetric numbers.** Ask what happens to 69 when it is turned. Let them run `sixty-nine`.
- **Checking every number up to a billion.** Ask how long that would take. Let them run `billion`.

## Prerequisites

- Reading a number digit by digit.
- Counting with place values, such as how many numbers have a given number of digits.
