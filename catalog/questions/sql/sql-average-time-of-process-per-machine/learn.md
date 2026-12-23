## Pattern

Measuring how long each item took when its start and its end are separate rows, then averaging for each group: pair the rows, subtract, group.

## Key insight

No single log row knows a length. Match each start with the end that has the same process and machine, so each process becomes one row with one length in minutes. Then average those lengths for each machine. Time order can't do the matching, because processes overlap.

## Questions that lead there

1. How many rows does P60 have in the log, and what does each one tell you? How many processes did machine 12 run? (picture: log)
2. Someone takes machine 12's last end minus its first start. What is in that stretch besides the processes? (picture: clock)
3. What are the three lengths on machine 12, and what is their average? (picture: clock)
4. You have the start rows in one hand and the end rows in the other. How do you find the end that belongs to P61? (picture: pairing)
5. After the matching, what does one row stand for, and how many rows are there? (picture: pairing)
6. Sort machine 12's entries by time. Which entry comes right after P60's start, and whose is it? (picture: neighbour)
7. The two times are text. What would you turn them into so that you can subtract, and what unit does the result have? (picture: minutes)
8. P63 runs for a few seconds. What happens to its length if you cut its stamps to whole seconds? (picture: fractions)
9. You have one length for each process. How do you get one number for each machine, and what does machine 12 divide by? (picture: averages)
10. Machine 14 ran one process. What is its average, and when do you round? (picture: averages)
11. Could you bring a process's two rows together without a join? What would you group by? (picture: folded)

## Traps

- **Taking the whole stretch.** The query reports a machine's last end minus its first start. Ask: "Does the machine's whole day equal the length of any one process?" Let them run `several-per-machine`.
- **Taking the next entry as the end.** The query sorts by time and pairs each start with the entry after it. Ask: "What comes after a start if another process starts before this one ends?" Let them run `overlapping-machine`.
- **Cutting off fractions.** The query turns each stamp into whole seconds and subtracts. Ask: "What does 12:00:00.250 become after the cut?" Let them run `fractional-stamps`.
- **Dropping machines with one process.** The query keeps only machines with more than two log rows. Ask: "How many log rows does a machine with one process have?" Let them run `single-process-machine`.

## Prerequisites

- Matching rows of a table with other rows by a shared value.
- Grouping rows and averaging within each group.
- Subtracting two times to get a length, and changing its unit.
- Rounding a number to a fixed number of decimals.
