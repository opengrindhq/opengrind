## Pattern

Two pointers on the range of free numbers, where each letter safely takes one end.

## Key insight

For an I, place the smallest free number: everything left is higher, so any of it can come next. For a D, place the largest free number, and everything left is lower.

## Questions that lead there

1. Show `question`. What does each letter say about two neighbours in the list?
2. How would you find a list with no cleverness at all? Show `every-order`, then step through it.
3. How many orders are there for ten letters?
4. The first letter is I. You must place a number now, without knowing the one after it. Which number can't go wrong?
5. What is the answer for a D?
6. After a few letters, which numbers are still free? How few variables can describe them?
7. Now show `low-or-high`, then step through it. Before each step, ask which end the letter takes. After it, ask where the blue block lies.
8. The letters are used up. How many numbers are left, and why does the last one fit?

## Traps

- **Counting down from the top for a D.** Taking n minus the count placed so far repeats a number once an I has gone first. Let them run `trap-id`.
- **Taking the wrong end.** Ask what is left above the largest number once an I has taken it. Let them run `all-increase-four`.
- **Forgetting the last number.** Ask how many numbers the letters place, and how many the list needs. Let them run `single-increase`.
- **Starting the top end one too low.** With n letters the largest number is n, not n minus 1. Let them run `single-decrease`.

## Prerequisites

- Building a list from left to right.
- Saying why a choice made now can't cause trouble later.
