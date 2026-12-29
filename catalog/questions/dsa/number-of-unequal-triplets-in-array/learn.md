## Pattern

Hashing: count how many positions hold each value, then build the answer from the counts with running totals.

## Key insight

A good triple takes one position from each of three different values. So only the number of positions holding each value matters, and each value's group can be joined to the pairs built from earlier groups.

## Questions that lead there

1. Show `question`. Which three comparisons make a triple count?
2. How would you find the answer with no cleverness at all? Show `every-triple`, then step through it.
3. How many triples is that for 100 values? For 100,000?
4. Look at the green columns. Which values do they hold, and why are there exactly four of them?
5. If one of the 5s moved to another place in the array, would the answer change?
6. So what do you need to know about each value? Show `gather`, then step through it.
7. Say you know every pair made from earlier groups. A new group of size 2 arrives. How many new triples does it make?
8. Where do the pairs themselves come from? Show `combine`, then step through it.
9. In what order must the three totals change, and why?

## Traps

- **Comparing only neighbours in the triple.** Ask: "What do the first and last positions hold?" Let them run `zig-zag-trap`.
- **Raising the singles total before the pairs and triples.** Ask whether a group may join itself. Let them run `three-equal`.
- **Counting each set of three values once.** Ask how many positions could stand in for each value. Let them run `example-1`.

## Prerequisites

- Arrays and nested loops.
- A hash map that keeps a count for each key.
- Multiplying independent choices: 2 ways, then 3 ways, is 6 ways.
