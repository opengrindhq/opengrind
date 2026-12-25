## Pattern

Counting by value: when there are many items but few different values, tally the values and work on them instead of the items.

## Key insight

Two people of the same age have the same limit and may ask the same ages. So the answer depends only on how many people have each age, and one multiplication counts all the requests from one age to another.

## Questions that lead there

1. Show `question`. A 20 may ask an 18. May that 18 ask the 20 back?
2. For an asker of age 30, which ages may they ask? Is that one unbroken range?
3. How would you count the requests with no cleverness at all? Show `every-pair`, then step through it.
4. How many pairs is that for 20,000 people?
5. Look at the two rows for age 18. What is the same, and what is different?
6. So what do you need to know about the people, if not who they are? Show `tally`, then step through it.
7. Two people are 20 and two are 18. How many requests go from the 20s to the 18s?
8. How many go among the two people of 20? Why is it not 2 × 2?
9. Show `by-age`, then step through it. Before each step, ask which ages the shaded range will cover.
10. How many rows and columns can that grid need, however many people there are?

## Traps

- **Skipping people of the same age.** Ask: "Can two people who are both 40 ask each other?" Let them run `two-same-age`.
- **Letting in an age exactly at the limit.** Ask: "Is 24 above the limit for an asker of 34, or on it?" Let them run `boundary-equal-excluded`.
- **Counting requests to oneself.** Ask who is still in the group when one of its people looks for someone to ask. Let them run `all-same-age`.
- **Taking off the self-request for an age that can't ask itself.** Ask what the total should be for three people aged 14. Let them run `same-age-too-young`.

## Prerequisites

- Counting how many items have each value, in a list indexed by the value.
- Nested loops, and what they cost.
