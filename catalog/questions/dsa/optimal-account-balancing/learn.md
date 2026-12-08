## Pattern

Many debts that net out to a few balances, where the job is to find the fewest payments that clear them.

## Key insight

A group of people whose balances add to zero settles with one payment fewer than its size. So the fewer groups the people are split into, the more payments are needed. The task is to find the split with the most groups.

## Questions that lead there

1. Once the payments are netted out, how many numbers do you really have to deal with?
2. What is the cheapest way to settle two people whose balances cancel out?
3. If three people's balances add to zero, how many payments do they need among themselves?
4. Does it help to settle people who are not next to each other in the list? Why?
5. With at most 12 people, how many ways are there to choose a subset? Could you try all of them?

## Traps

- **Settling in list order.** Ask: "Do the people who cancel out sit next to each other?" Let them run `in-order-trap`.
- **Forgetting the groups.** Ask what a group of three zero-sum people costs. Let them run `two-separate-pairs`.

## Prerequisites

- Netting a list of signed amounts into one balance per person.
- Bitmasks: writing a subset of 12 items as one number.
