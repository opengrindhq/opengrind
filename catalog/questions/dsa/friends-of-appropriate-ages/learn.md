## Pattern

Tally the items into groups, then add up whole ranges of groups instead of single items.

## Key insight

Two people of the same age follow the same rules, so the answer only depends on how many people have each age. There are only 120 ages, so the work is per age, not per pair of people.

## Questions that lead there

1. Write the loop over every pair. How many pairs is that for 20,000 people?
2. Does the order of the people change the count, or only how many people have each age?
3. For a person of age `x`, which ages can they ask? Is that set one range?
4. If you know how many people have each age, how many requests does one age send to a range of ages?
5. When the asker and the person asked are the same age, how many people can they ask?

## Traps

- **Skipping same-age pairs.** Ask: "Can two people who are both 40 send each other a request?" Let them run `two-same-age`.
- **Reading the limit as allowed.** Ask: "Is someone exactly seven plus half the asker's age allowed, or only someone above it?" Let them run `boundary-equal-excluded`.
- **Asking yourself.** Ask what happens to the count when the asker is in their own range. Let them run `all-same-age`.

## Prerequisites

- Counting how many items fall in each group.
- Adding up a range of a list of numbers.
