## Pattern

Comparing a string with itself, one gap at a time. For a fixed distance between the two copies, one walk counts the matches in a row.

## Key insight

Fix the gap d between the two starts. Every comparison is then between a letter and the one d places later, so one walk covers them all. The gap also gives the overlap rule: copies d apart are clear of each other exactly when they have at most d letters. So each run of matches counts for at most d.

## Questions that lead there

1. Show `question`. Which piece appears twice? Do its two copies share a box?
2. How would you find the longest one with no cleverness at all? What are you choosing when you choose two copies?
3. From two starts, when do you stop matching? There are two reasons. Show `every-start-pair`, then step through it.
4. Starts 0 and 2 compare the letters at 1 and 3. Which other pair of starts compares those same two letters?
5. What do those two pairs of starts have in common?
6. So fix how far apart the copies are. Which letters do you compare, and what do you count?
7. What happens to the count at a match, and at a mismatch?
8. The copies are d apart. How long can they be before they overlap?
9. Show `gap-scan`, then step through it. Before each step, ask for the run, and how much of it counts.
10. A run ends at i and k letters of it count. Where does that copy start?

## Traps

- **Letting the copies overlap.** Ask where the two copies of aa start in aaab. Let them run `overlap-trap`.
- **Capping one letter too short.** Ask whether two copies may touch. Let them run `example-2`.
- **Carrying the run across a mismatch.** Ask whether a copy can skip a letter. Let them run `binary-random`.
- **Returning an empty string when nothing repeats.** Ask what the caller should get for a string with no repeat. Let them run `example-3`.

## Prerequisites

- Strings, and reading letters by position.
- Two nested loops, and counting matches in a row.
