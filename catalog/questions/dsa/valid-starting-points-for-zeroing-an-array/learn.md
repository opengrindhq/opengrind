## Pattern

Prefix sum in one variable: a single pass that compares the total before each zero with the total after it.

## Key insight

Each bounce takes 1 from one side and sends the pointer to the other, so the sides take turns. Both run out only when their totals are equal, or one apart with the larger side first.

## Questions that lead there

1. Show `question`. What makes one choice, and how many choices does this list have?
2. Show `walk`, then step through it. What happens when the pointer meets a cell above zero?
3. After a bounce, which cells does the pointer cross before it bounces again?
4. How would you count the valid choices with no cleverness? Show `every-choice`, then step through it.
5. How many bounces can one walk have, and how far can the pointer go between two of them?
6. Which side does each bounce take from? Show `turns`, and ask for the order of the letters before each row.
7. When does the pointer leave, and what must be true of the other side then?
8. Equal, one apart, two apart: how many directions are valid for each?
9. At a zero, you know the total of the whole list and the total on the left. What is the total on the right? Show `two-sides`, then step through it.

## Traps

- **Adding 2 when the sides are one apart.** Ask: "Head to the smaller side first. Who is left with a 1?" Let them run `one-apart-trap`.
- **Counting only equal sides.** Let them run `one-apart-pair`, where no zero has equal sides and the answer is 2.
- **Adding 1 when the sides are equal.** Ask whether the first direction matters there. Let them run `equal-sides`.
- **Skipping a zero at an end of the list.** Ask for the total of an empty side. Let them run `two-zeros`, then `one-apart-pair`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a total while you walk through a list.
