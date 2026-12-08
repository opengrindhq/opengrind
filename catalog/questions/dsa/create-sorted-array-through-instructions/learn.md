## Pattern

Counting, where each step asks how many earlier items sit below and above a new one.

## Key insight

The cost depends only on two counts, so keep a tally by value rather than by position. Counts below a value are prefix sums of that tally, and a structure that updates and reads prefix sums in a few steps makes every insert cheap. The count above is the total so far minus the count up to the value.

## Questions that lead there

1. Write the brute force. For each insert, how do you find how many numbers are below it and above it? How many steps is that for 100,000 inserts?
2. The numbers are whole numbers up to 100,000. If you kept one tally per value, what would an insert change?
3. To get the count below a value, you add up tallies for smaller values. How many tallies is that, one insert at a time?
4. Could you keep those sums up to date as tallies change, reading and updating each in only a few steps?
5. Once you know the count up to a value and the count so far, how do you get the count above it?
6. Given both counts, which one do you pay, and which side do numbers equal to the new one belong on?

## Traps

- **Always paying the count below.** Ask what a new number costs when it is the largest so far. Let them run `low-only-trap`.
- **Counting equal numbers as smaller.** Ask which side a number equal to the new one belongs on. Let them run `ties-in-middle`.
- **Sizing the table by how many numbers there are.** Ask what range the table must cover. Let them run `wide-gap-pair`.
- **Letting the total overflow.** Ask whether the running sum can pass 10^9 + 7 over 100,000 inserts. Let them run `random-row`.

## Prerequisites

- Prefix sums, and how a running count is updated.
- Binary numbers: how the lowest set bit moves an index up or down.
- Reducing a large total modulo a prime.
