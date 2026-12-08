## Pattern

Counting numbers with a fixed ending and a limit on every digit, by counting the part in front of the ending.

## Key insight

A powerful number is some leading part followed by `s`. Counting leading parts below a bound is a left-to-right count: at each position, every smaller allowed digit starts a family of parts, and the positions after it are free.

## Questions that lead there

1. Write one powerful number as two pieces. What is the second piece, and what is the first?
2. How many powerful numbers are there up to a bound? Can you list them for a bound like 1000?
3. Can you count the leading parts up to a bound without listing them? Start with the first digit.
4. If a digit is smaller than the bound's digit in that position, how many numbers come out of that choice?
5. What happens when a digit of the bound is above the limit?
6. How do you handle the lower end of the range?

## Traps

- **Ignoring the limit on the other digits.** Ask: "Must every digit be small, or only the ending?" Let them run `one-digit-limit`.
- **Leaving out finish.** Ask whether the last number of the range can be powerful. Let them run `single-number`.
- **Forgetting the lower end.** Ask which counted numbers lie below start. Let them run `low-start`.

## Prerequisites

- Place value, and what it means for a number to end in some digits.
- Counting with products: each free position multiplies the choices.
- Scanning a number's digits from left to right.
