## Pattern

Greedy on sorted digits: give the heaviest place the best digit allowed, then move to the next place.

## Key insight

A heavier place outweighs all the lighter ones together. Above zero, small digits go first, after the smallest digit that isn't zero. Below zero, the size should be as big as possible, so large digits go first.

## Questions that lead there

1. Show `question`. What is each digit worth in the place where it stands?
2. Trying every order would work. How many orders can 16 digits have?
3. Swap two digits so that the smaller one is further left. Does the value go up or down?
4. So which order would be the smallest, if a zero could lead?
5. A zero can't lead. Which digit should take the front, and where is it once the digits are sorted? Show `front-digit`, then step through it.
6. Why do the other digits keep their order? Show `above-zero`, then step through it. At each place, ask which digits were still free.
7. Now try `-4061`. Which is smaller, `-1046` or `-6410`? Show `wrong-below-zero`, then step through it.
8. So what do we want from the size of a negative number? Show `below-zero`, then step through it.
9. Can a zero end up in front in the negative case?

## Traps

- **Leaving a zero in front.** The sorted digits of 42010 read as 124, which has lost two digits. Let them run `example-4`.
- **Using the positive rule below zero.** Ask which of two negative numbers is further below zero. Let them run `negative-trap`.
- **Fixing only the front.** Moving the smallest digit that isn't zero to the front, and leaving the rest as written, isn't enough. Let them run `typical`.
- **Sorting the minus sign with the digits.** Ask what the text of a negative number starts with. Let them run `example-2`.
- **Forgetting zero.** The search for a digit that isn't zero never finds one. Let them run `zero`.

## Prerequisites

- Place value: what a digit is worth in each place.
- Sorting a short list or string.
- Comparing negative numbers.
