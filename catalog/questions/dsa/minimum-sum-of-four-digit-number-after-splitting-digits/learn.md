## Pattern

Give the cheapest place values to the largest digits.

## Key insight

The sum is a weighted total of the four digits: a tens place counts ten times and a units place counts once. Since every digit is non-negative, the two smallest digits should take the tens places and the two largest should take the units places, and no number ever needs a third digit.

## Questions that lead there

1. What is one digit worth in a tens place, compared with a units place?
2. Which two digits should be multiplied by ten?
3. Could putting a digit in a hundreds place ever help?
4. What does a zero in a tens place do to the number it starts?

## Traps

- **Cutting the sorted digits into adjacent pairs.** That gives the third-smallest digit a tens place and the second-smallest a units place; `sorted-adjacent-trap` fails it.
- **Forbidding a leading zero.** A zero can be a tens digit and leave a one-digit number; `no-leading-zero-trap` fails a version that insists on two digits.
- **Keeping the original order of the digits.** The digits may be rearranged, so reading them as given fails `four-three-two-one`.

## Prerequisites

- Place value in base ten.
- Sorting a handful of values.
