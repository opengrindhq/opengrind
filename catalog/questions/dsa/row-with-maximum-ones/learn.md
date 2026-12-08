## Pattern

A running best. Walk through the rows once, and keep only the best row seen so far.

## Key insight

Each row needs only one number, its count of ones. Once a row has been beaten, it can be forgotten, so you never need to store the other rows. Replace the best only on a strict win, and the smallest row number wins ties.

## Questions that lead there

1. How many ones are in the first row? How would you count them?
2. How do you know which row has the most? Can you tell before you have seen every row?
3. What do you need to remember as you go down the grid?
4. When should the remembered row change? What about a tie?

## Traps

- **Taking the last of the tied rows.** Ask: "Which row does the problem say to pick on a tie?" Let them run `ties-three-rows`.
- **Comparing only with the row before.** Ask: "If row 2 beats row 1, does it also beat row 0?" Let them run `neighbour-trap`.

## Prerequisites

- Loops over a list of lists.
- Counting with a running total.
