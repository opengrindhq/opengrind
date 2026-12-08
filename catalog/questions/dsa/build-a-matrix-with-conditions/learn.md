## Pattern

Two sets of ordering facts, each turned into one order of the numbers, then combined into a grid.

## Key insight

The rows and the columns can be handled separately. An order exists for a set of "must come before" facts exactly when no chain of facts loops back on itself. Once you have a row order and a column order, each number has its place in the grid.

## Questions that lead there

1. Which numbers must come before which? Draw the rules as arrows.
2. If the arrows form a loop, can any order satisfy them all?
3. Which numbers can come first in an order, if nothing must sit above them?
4. Once a number is placed, what changes for the numbers it must come before?
5. Do the row order and the column order have to be the same? Why or why not?

## Traps

- **One order for both.** Ask: "Do the row rules say anything about the columns?" Let them run `cols-disagree`.
- **Ignoring a loop.** Ask what a loop of rules means for any order. Let them run `no-cycle-trap`.
- **Duplicated rules.** When a rule appears twice, does it still count twice? Let them run `repeated-conditions`.

## Prerequisites

- Graphs as arrows between items, and what a loop in them means.
- A queue and a count of incoming arrows for each item.
- Placing items on a grid by their two positions.
