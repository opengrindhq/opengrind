## Pattern

Count the rolls as rounds of a search over the squares. The first round that reaches the last square gives the answer.

## Key insight

Each roll is one move, so the first time a search reaches the last square gives the fewest rolls. A snake or ladder applies when you land on it, and only once per roll.

## Questions that lead there

1. What does one roll move you past, in terms of squares?
2. If you try every roll from the start, and then every roll from each square you reached, what do you know after each round?
3. Where does a snake or ladder change your square, and how many can apply in one roll?
4. Can you reach a square by two different routes? Does it matter which one comes first?
5. When can the search stop?
6. What does the search need to remember about each square?

## Traps

- **Following a ladder to a second ladder.** Ask: "After the ladder lands you, does the square you reach send you anywhere?" Let them run `chained-jumps`.
- **Treating a snake as a choice.** Ask: "Does the rule let you stay on a square that holds a snake?" Let them run `optional-jumps`.

## Prerequisites

- Breadth-first search, or another search that finds the fewest steps.
- Mapping a zig-zag numbering onto the rows and columns of a grid.
