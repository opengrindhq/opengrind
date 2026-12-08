## Pattern

A net total per group, where some rows add to the group and others take away, and some groups have only one kind of row.

## Key insight

Each crate has moves that bring money in and moves that send it out. One signed total per crate gives the net. A crate with only one kind of move still needs a total for the missing kind, and that total is zero, not a missing value.

## Questions that lead there

1. Add up CR-01 in the example by hand. Which moves are sales and which are purchases, and what is the net?
2. For CR-03, which move adds money and which takes it away?
3. If a crate had no sales at all, what would its sales total be? Is that a number or nothing?
4. What happens to the net when you subtract a total that is nothing from a total that is a number?
5. Could you do the work in one pass over the moves, with one running total per crate? What would each move add or take away?
6. Does the order of the moves in the table change any crate's total?
7. If CR-02 had made a loss, would your query still report it, and with what sign?

## Traps

- **Only counting one kind of move.** They build a list of sales and a list of purchases and join them, dropping a crate that has one kind only. Ask: "What does your result show for a crate that was only ever bought?" Let them run `only-buys-crates`.
- **Subtracting totals that may be missing.** They take the difference of two totals, one of which is nothing. Ask: "What is the sales total for a crate with no sales, and what is nothing minus 12.50?" Let them run `only-buys-crates`.
- **Reporting only gains.** They stop a loss at zero. Ask: "Is CR-30 a gain, and how does your report show a loss?" Let them run `loss-crate`.
- **Ignoring the direction.** They add every move's pounds together. Ask: "Does a purchase raise or lower what the shop has made?" Let them run `interleaved-trades`.

## Prerequisites

- Grouping rows and summing within each group.
- Subtracting one total from another.
- Knowing that a sum over no rows is not zero in SQL.
- Reading a table where each row is one event with a direction.
