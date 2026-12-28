## Pattern

Turn "is this a peak?" into a flag of 1 or 0 for each index, and keep the flags in a Fenwick tree, so that changing one flag and adding up a range are both quick.

## Key insight

A check reads three values, so changing one value can change only three checks: its own and its two neighbours'. The flags stay right after three checks. Counting peaks is then adding flags, and a Fenwick tree adds a range without visiting every flag in it.

## Questions that lead there

1. Show `question`. Which values are peaks at first, and what happens to them when index 2 becomes 7?
2. Why can't the first or last index of a range count as a peak?
3. What is the plainest way to count? Show `check-each`, then step through it. How much of the second count is work already done?
4. What does that cost for 100,000 counts over 100,000 values?
5. Suppose we remember whether each index is a peak. One value changes. How many of those results could now be wrong?
6. Show `three-checks` one stage at a time. Which rows hold the changed value?
7. If each peak is a 1 and everything else a 0, what does a count query become? Show `peak-flags`, then step through it. Before each update, ask which flags will change.
8. Adding a wide range of flags is still slow. What if we kept running totals of the flags? What would one change do to them?
9. So we want sums where each flag is in only a few. Show `blocks` up to the flags each block counts. What rule gives a block's length?
10. How would you add the first 6 flags? Which blocks hold the flag at position 3? Show the last two stages.
11. A count from 2 to 5 needs which two reads? Show `flag-blocks`, then step through it. Before each step, ask which stored counts will be read or changed.
12. What if we checked only the index that changed? Show `stale-flag`, then step through it.

## Traps

- **Checking only the changed index.** Ask: "Who else looks at this value?" Let them run `update-next-to-peak`: it gives 1, not 0.
- **Counting the ends of the range.** Ask whether both neighbours are inside the range. Let them run `zigzag-small`: the second answer comes out as 3, not 1.
- **Subtracting for a range of one index.** The first read then stops before the second one does. Let them run `example-4`: the last answer comes out as -1, not 0.
- **Always adding one when a flag changes.** A flag can go down too. Let them run `value-limits-peak`: the second answer comes out as 2, not 0.
- **Counting equal neighbours as lower.** A peak is strictly higher. Let them run `flat-array`: it gives 2, not 0.

## Prerequisites

- Prefix sums, and how a range is one total minus another.
- Writing a number as a sum of powers of two.
- Working out which stored results a change can affect.
