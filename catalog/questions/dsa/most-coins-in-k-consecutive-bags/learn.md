## Pattern

Only a few windows of a fixed size can be the best, and running totals over sorted stretches give each one's sum by a subtraction.

## Key insight

Slide a run one bag. The sum can stop rising and start falling only where the run starts on a stretch's first bag or ends on a stretch's last bag. So two runs for each stretch are enough.

## Questions that lead there

1. Show `question`. Which run of 4 bags looks best to you, and how did you total it?
2. The line can be a billion bags long. Why can't we try a run at every bag?
3. Slide a run one bag to the right. Which bags change the sum?
4. Show `slide`, and step through it. What lines up in each row where the sum peaks?
5. Take a run where nothing lines up. Can sliding it one way or the other ever leave you worse off?
6. So which runs do we need to try for each stretch?
7. How would you total one run from the list of stretches? Show `scan`, then step through it. How many checks is that for 100,000 stretches?
8. Say you knew the coins from bag 1 up to any bag. How would you get the coins in bags 7 to 10?
9. What do we have to do to the stretches before we can keep a total along the line? Show `totals`, then step through it.
10. The totals stop at the ends of stretches. How do you get the coins up to bag 10, in the middle of one?
11. Show `subtract`, then step through it. How much work is each run now?

## Traps

- **Trying only runs that start on a stretch.** Ask whether the best run has to begin where a stretch begins. Let them run `ends-trap`.
- **Trying only runs that end on a stretch.** The mirror of the same mistake. Let them run `example-4`: it gives 9, not 10.
- **Counting a stretch whole when the run stops inside it.** Ask how many bags the two share. Let them run `dense-blocks-increasing`.
- **Forgetting to sort.** A total along the line means nothing if the stretches are out of order. Let them run `far-ends-large-coords`.
- **Off by one at the run's last bag.** A run of k bags that starts at left ends at left + k - 1. Let them run `k-of-one-among-gaps`.
- **A 32-bit total.** Let them run `whole-line-run` in a language with fixed-size integers.

## Prerequisites

- Sorting a list by its first value.
- Running totals: the sum of a range as one total minus another.
- Binary search for the last value that is at most x.
