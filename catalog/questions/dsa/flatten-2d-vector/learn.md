## Pattern

Walk a list of lists with two indexes, a row and a place in that row, that only move forward.

## Key insight

A row is used up when the place equals the number of values it holds. An empty row holds none, so it is used up at place 0. One loop passes both kinds, and each row is passed at most once.

## Questions that lead there

1. Show `question`. Which values come out, and in what order? What does the middle row add?
2. What is the plainest way to make the rows disappear? Show `copy-all`, then step through it.
3. What is now stored twice? What if the caller wanted only the first value?
4. The rows already hold the values in order. What is the least you need to remember between two calls?
5. `next` has just returned the last value of a row. What is the place now, and how does it compare with the number of values in the row?
6. You enter an empty row at place 0. What does the same comparison say?
7. What should happen while the current row is used up? When does that stop?
8. Show `two-indexes`, then step through it. Stop at the first `has_next`. Which rows did it pass, and why was each one safe to pass?
9. Step to the second `has_next`. Why does nothing move?
10. Step to the last `next`. Nobody called `has_next` before it. What did `next` have to do first?
11. What if you pass only one row, with an `if`? Show `one-row-trap`, then step through it. What should `has_next` say?
12. One call may pass many rows. How many rows can all the calls pass together?

## Traps

- **Looking only at the current row.** Ask what `has_next` says when the first row is empty. Let them run `edge-empty-first-row`.
- **Passing only one row.** Ask how many empty rows can follow a row that has run out. Let them run `edge-empty-last-rows`.
- **A check that uses up a value.** Ask what two checks in a row should say. Let them run `trap-repeated-has-next`.
- **Passing rows only in `has_next`.** Ask what a call of next reads when the row has just run out. Let them run `typical-two-rows`.

## Prerequisites

- Lists of lists, and reading them by position.
- Writing a class that remembers its state between calls.
