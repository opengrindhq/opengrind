## Pattern

Count matches by remembering how many of each value you have already passed.

## Key insight

A new position forms a pair with every earlier position that holds the same number. So its share of the pairs is just the number of earlier copies, and you can get that from a running count without looking back.

## Questions that lead there

1. Take one position. How many earlier positions hold the same number?
2. Does the position matter for the count, or only its number?
3. Can you find the earlier copies without scanning the list again?
4. What do you need to remember about the positions you have passed?
5. In what order must you add to the total and update the count for a number?

## Traps

- **Only neighbours.** Ask: "Must the two equal numbers sit side by side?" Let them run `far-apart-pair`.
- **Counting numbers, not pairs.** Ask: "How many pairs can five equal numbers make?" Let them run `all-equal-small`.

## Prerequisites

- Lists, and looping through them once.
- Keeping counts in a map from value to count.
- Choosing two of n items: n times (n - 1) divided by 2.
