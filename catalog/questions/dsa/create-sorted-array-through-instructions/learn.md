## Pattern

Counting by value: each step asks how many earlier numbers sit below and above a new one, and a Fenwick tree keeps those counts quick to read and to change.

## Key insight

The cost depends only on how many numbers of each value are in the container. So `low` is a sum over smaller values. The numbers inserted so far, minus the count up to and including the new value, gives `high`. Blocks of values make each of those counts a few additions.

## Questions that lead there

1. Show `question`. The second 4 goes in next. What are `low` and `high`, and where does the other 4 count?
2. Does the order inside the container matter for the cost? What is enough to remember about each value?
3. Show `scan-tallies`, then step through it. Which tallies add up to `low`, and which to `high`?
4. How many tallies does that add up for 100,000 inserts with values up to 100,000?
5. Raising a tally is one step and a sum is many. What if some sums were kept ready-made?
6. Show `blocks` up to the values each block counts. How many values does block 6 count, and why?
7. Which blocks add up to every value from 1 to 3? Now show the blocks one read adds up.
8. Then 5 goes in. Which blocks must go up? Now show them.
9. You can count the numbers up to any value. How do you get `low` from that? How do you get `high` without a second tree?
10. Show `count-with-blocks`, then step through it. At the second 4, why does green come to one more than blue?

## Traps

- **Always paying the count below.** Ask what a new number costs when it is the largest so far. Let them run `low-only-trap`.
- **Counting equal numbers as smaller.** Ask which side a number equal to the new one belongs on. Let them run `ties-in-middle`.
- **Sizing the table by how many numbers there are.** Ask what range of values it must hold. Let them run `wide-gap-pair`.
- **A total that overflows.** Ask how large the total can get over 100,000 inserts, and whether 32 bits hold it. Let them run `closing-in-row`.

## Prerequisites

- Prefix sums: the count of everything up to a point.
- Writing a small number as a sum of powers of two.
- Taking a remainder of a large total.
