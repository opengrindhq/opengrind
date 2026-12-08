## Pattern

Grouping rows by two keys at once, then keeping the groups that hold two or more different values of a third column.

## Key insight

Each day is its own world for a visitor. A visitor qualifies when some single day holds two or more different stops. Repeats of one stop do not count, and stops on separate days never combine.

## Questions that lead there

1. Take visitor 1 in the example. Which plays would you put side by side to decide whether visitor 1 qualifies?
2. Visitor 2 played A1 on two different days. Does that show two different stops on one day?
3. If you counted each visitor's plays with no regard to the day, what would visitor 3 look like, and why would that be wrong?
4. Suppose a visitor played A1 twice on one day and nothing else. Should the repeat add to the count of different stops?
5. How could you make one group per visitor and per day, so each group holds only one day's plays?
6. Inside one of those groups, what could you measure to tell whether the day qualifies?
7. Once you have the qualifying groups, how do you get one row per visitor, in ascending order?

## Traps

- **Counting plays, not stops.** They count the rows in each visitor-day group, so one stop replayed counts as two. Ask: visitor number 1 plays the same stop three times on one day. How many different stops is that? Run `repeat-same-stop`.
- **Grouping by visitor alone.** They merge all of a visitor's days, so plays on separate days look like one day. Ask: a visitor plays stop A1 on the tenth and stop B2 on the eleventh. Did they play two stops on one day? Run `cross-day-mix`.
- **Repeat rows for many days.** They list a visitor once for every qualifying day. Ask: how many rows does visitor number 7 give if they qualify on three days? Run `many-qualifying-days`.
- **Empty table.** They return a made-up row, or an error, when there are no plays. Ask: if there are no plays at all, what should the answer look like? Run `empty-table`.

## Prerequisites

- Grouping rows by more than one column.
- Counting different values inside a group.
- Filtering groups after grouping, compared with filtering rows before it.
- Sorting a result and removing repeated rows.
