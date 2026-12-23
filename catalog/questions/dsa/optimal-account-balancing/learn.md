## Pattern

Bitmask DP: an answer for every choice of people, each built from choices one person smaller.

## Key insight

People whose balances add to zero can settle among themselves in one payment fewer than their number. So every separate group saves one payment. The fewest payments is the number of people with a nonzero balance, minus the most groups.

## Questions that lead there

1. Show `question`. Which person needs no new payment, and how can you tell?
2. What do you need to keep about each person? Show `net`, then step through it.
3. Four people are left. Settle them in number order. Show `in-order`, then step through it. How many people does each payment finish?
4. Can you do it in two payments? What is true of each pair you chose?
5. If three people's balances add to zero, how many payments are always enough? Why can't fewer join all three?
6. So what do you want as many of as possible?
7. How many choices of people are there, with 4 people and with 12?
8. Show `groups` at its first step. Which rows add to zero?
9. A row doesn't add to zero. Why does leaving one person out lose nothing? Step to row 7.
10. All four add to zero, and one group is found inside. What must be true of the others? Step to the end.

## Traps

- **Settling in number order.** Ask how many people each payment finished. Let them run `in-order-trap`.
- **Treating everyone as one group.** One payment fewer than the people is always enough, but not always the fewest. Let them run `two-separate-pairs`.
- **Counting people at zero.** They take no part. Let them run `equal-chain`, where three of five people are at zero.
- **Adding a group when the sum isn't zero.** Ask what the best smaller choice already counts.

## Prerequisites

- Adding up signed amounts into one balance per person.
- Bitmasks: writing a choice of 12 people as one number.
- Building an answer from the answers to smaller cases.
