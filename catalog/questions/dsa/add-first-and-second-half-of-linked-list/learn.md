## Pattern

Two positions walking the same way, one through each half, adding digits from the end and carrying as you go.

## Key insight

Addition works from the least significant digit. Once the list is cut in two, the last digit of each half is where the sum starts. Carry a single value forward, and write the ones digit of each total. Nothing else is needed except the leftover carry at the end.

## Questions that lead there

1. Before you split, how many nodes are there? Where does the middle sit?
2. If the count is odd, which half should the middle node join?
3. Which digit does an addition start from? Which digit of each half is that?
4. What do you do with a total of ten or more?
5. When both halves run out, is there anything left to write?
6. Can the answer start with a zero? What should you do about it?

## Traps

- **Splitting the odd list the wrong way.** Ask: "With three nodes, which half holds the middle one?" Let them run `odd-split-trap`.
- **Losing the last carry.** Ask what is left over when both halves are used up. Let them run `carry-trap`.
- **Leading zeros.** Ask whether the answer may start with a zero. Let them run `leading-zero-trap`.
- **Empty input.** Ask what the sum of two empty halves is, and what the list should hold. Let them run `empty-list`.

## Prerequisites

- Walking a singly linked list and reading its values in order.
- Adding two numbers by hand, digit by digit, with a carry.
- Building a linked list from a sequence of values.
