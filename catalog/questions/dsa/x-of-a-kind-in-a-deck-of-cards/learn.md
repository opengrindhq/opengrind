## Pattern

Count how often each value appears, then ask one question about all the counts together.

## Key insight

Every group has the same size, and that size must divide every count. The biggest size that divides all the counts is their greatest common divisor. If that number is at least 2, the deck can be split. Checking that one number is enough, because any valid size divides it.

## Questions that lead there

1. What does one group look like? How many cards does each group have, and what must they all show?
2. Take one number that shows up six times. Which group sizes can split those six cards?
3. Now add a second number that shows up nine times. Which sizes split both?
4. Is there a single biggest size that splits every count? How would you find it?
5. What if that biggest size is one?

## Traps

- **Assuming pairs.** Ask: "Must every group be two cards?" Let them run `three-of-each`.
- **Only checking the smallest count.** Ask whether the smallest count has to divide the others. Let them run `uneven-counts`.
- **Forgetting the minimum size.** Ask what a deck of one card should give. Let them run `lone-card`.
- **Zero as a number.** Ask whether the number 0 needs any special treatment. Let them run `value-ceiling`.

## Prerequisites

- Counting with a map or table.
- Greatest common divisor, and the Euclidean method to compute it.
