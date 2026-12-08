## Pattern

Measuring how long each item took when its start and its end come as separate rows, then summarising per group.

## Key insight

Each process has two rows, and its length is the gap between them. Work out one length per process first, then average those lengths per machine. An average over raw rows, or the time from a machine's first start to its last end, is a different number.

## Questions that lead there

1. On the example, how long did machine 1's process P1 run, from its start row to its end row?
2. Machine 1 has six log rows. How many lengths should its average use?
3. If you took the first start and the last end on machine 1, how long would that span be? Is that the length of any one process?
4. Which two rows belong to P2, and what tells you so?
5. Do P4 and P5 on machine 2 overlap in time? Would that change how many lengths you average?
6. Stamps are text and can carry fractions of a second. What happens to a quarter second if you cut the stamp down to whole seconds?
7. Once you have one length per process, what is the last step to get one number per machine?

## Traps

- **Taking the whole span.** They report the first start to the last end on a machine. Ask: does machine 1's span match any single process? Let them run `several-per-machine`.
- **Cutting off fractions.** They turn each stamp into whole seconds and subtract. Ask: what does 12:00:00.250 become after the cut? Let them run `fractional-stamps`.
- **Dropping thin machines.** They keep only machines with several log rows. Ask: how many rows does machine 5 have, and is a process reported for it? Let them run `single-process-machine`.
- **Trusting row order.** They pair each row with the row below it. Ask: what if the end row of a process is logged before its start? Let them run `out-of-order-rows`.

## Prerequisites

- Subtracting one time from another to get a gap.
- Grouping rows and computing an average per group.
- Rounding a number to a fixed number of decimals.
- Telling apart a row from a process when one process has two rows.
