## Pattern

Two values set the boundaries. Every other entry is tested against them once.

## Key insight

An entry has a smaller value somewhere in the list and a greater one somewhere in the list exactly when it lies strictly between the lowest and the highest value. The rest of the list does not matter, and copies of the boundary values never qualify.

## Questions that lead there

1. If you pick one entry, what must be true of the list for it to count?
2. Which values in the list could make that true or false for every entry?
3. What happens to an entry that equals the lowest value, however many copies there are?
4. Can you know the answer after you find only two numbers from the list?
5. What is left to do once you know those two numbers?

## Traps

- **Dropping one copy of each extreme.** Ask what happens when the lowest value appears twice. Let them run `lowest-repeated`.
- **Looking only at neighbours.** Ask whether a smaller value has to sit next to an entry. Let them run `typical-mix`.

## Prerequisites

- Finding the smallest and the largest value in one pass.
- Comparing values with strict inequalities.
