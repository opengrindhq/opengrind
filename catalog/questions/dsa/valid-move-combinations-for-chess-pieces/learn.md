## Pattern

Brute force over combinations: list each piece's choices, try every way to pick one for each piece, and check each pick by playing out its moves in time.

## Key insight

At most four pieces with at most 28 choices each give fewer than a hundred thousand combinations, so all of them can be checked. Store each choice as a path, the square at every second. Then two pieces clash when their paths hold the same square at the same second.

## Questions that lead there

1. Show `question`. Which squares can bishop A end on? Did you count staying where it is?
2. Show `choices`, then step through it. Why does B, one square further in, have more choices than A?
3. How many combinations do 8 choices and 10 choices make? How many can four pieces make at most?
4. So is it affordable to look at each one? What must we find out about it?
5. Show `one-combination` at its first stage. A goes three squares and B goes one. Will they clash? Then step through it.
6. They finish on different squares. Why does it still fail?
7. What could we store for each choice, so that the square at any second is one lookup? What does it hold after the piece has arrived?
8. Show `swap`. Do these two ever stand on one square at a whole second?
9. When can the check stop? Can anything change after the last piece arrives?
10. Show `all-combinations`, then step through it. Why does each row have one more red cell than the row above, from the third row on?

## Traps

- **Comparing only the final squares.** Ask which squares a rook stands on while it travels. Let them run `pass-through-rooks`.
- **Forgetting to stay put.** Ask how many choices a rook in the corner has. Let them run `lone-corner-rook`.
- **Letting a piece vanish when it arrives.** Ask where B is while A is still moving. Let them run `pass-through-bishops`.
- **Counting a swap as a clash.** Ask where the two pieces stand at each whole second. Let them run `adjacent-rooks-swap`.
- **Letting pieces block each other.** Ask whether the piece in front will still be there. Let them run `adjacent-rooks-swap`.

## Prerequisites

- Listing every way to pick one item from each of several lists, with nested loops or recursion.
- Moving on a grid by adding a row step and a column step.
