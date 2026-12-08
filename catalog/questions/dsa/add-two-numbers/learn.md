## Pattern

Column addition. Walk both lists together, add the digits in each column with the carry, and build the answer as you go.

## Key insight

Digits arrive least significant first, so each column can be added as soon as the carry from the column before is known. One pass is enough. The answer can need one node more than either list, so the loop must keep going while a carry is left.

## Questions that lead there

1. Add 81 and 17 on paper. Which column is first, and what happens when it adds up to ten or more?
2. What must you add in a column where one list has no node left?
3. What happens after both lists are empty but a carry is still in hand?
4. Why does the least significant digit being first make the walk easier?
5. How many nodes does the answer have compared with the longer list?

## Traps

- **Dropping the last carry.** Ask: "What is left over after the last column?" Let them run `final-carry-trap`.
- **Losing the carry between columns.** Ask: "Where does the carry from the first column go?" Let them run `carry-chain-trap`.
- **Stopping at the shorter list.** Ask: "What is left in the longer list?" Let them run `uneven-trap`.

## Prerequisites

- Linked lists: walking a list node by node.
- Addition with carries in decimal.
- Using a dummy node to build a new list.
