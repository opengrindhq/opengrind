## Pattern

Turn the equation around so the unknown is easy to check, or easy to work out.

## Key insight

`A / B = C` is exact only when `B × C = A`. So each of the ten digits can be checked with one multiplication. And since `A` and `C` are known, `A / C` gives all of `B` at once.

## Questions that lead there

1. Show `question`. Which part of the equation is unknown, and how much of it?
2. How many numbers could `B` be? Is that too many to check?
3. How would you check one of them? What does `A / B = C` say about `B × C`?
4. Show `try-digits`, then step through it. Which digit should we start from, and why?
5. Show `x-first`, then step through it. Why is 0 skipped here but not before?
6. Two of the three numbers are known. Could you find `B` with no tries at all?
7. Show `work-out` and step through it. Why does one division rule out every other number?
8. Once you have all of `B`, which of its digits do you return?

## Traps

- **Never trying 0.** Zero can be the last digit of `B`. Ask which digits they try. Let them run `missing-zero`.
- **Checking with whole-number division.** The remainder is thrown away, so a wrong digit can seem to match. Let them run `eighteen`.
- **Always reading the last digit of `B`.** The hidden digit may come first. Let them run `example-2`.

## Prerequisites

- Splitting a string and turning text into a number.
- Whole-number division and remainders.
