## Mark every poisoned second

Each strike poisons a run of seconds. Add every second that any strike covers to a set, then return the size of the set. Overlapping strikes add the same second twice to the list, but the set keeps it once, so the count is right.

It is correct, but the work grows with the duration. A duration of 10,000,000 with 10,000 strikes means up to 10^11 steps, and a set that can hold tens of millions of seconds. O(n × duration) time, and space for every poisoned second.

## Cap each gap at the duration

Look at each strike and the next one. A strike's poison lasts until the next strike resets it, or for its full duration, whichever comes first. So each strike adds the smaller of the duration and the gap to the next strike. The last strike has no next one to cut it short, so it always adds its full duration.

On the first example, `time_series = [3, 5, 9]` with `duration = 4`:

| Strike | Next strike | Gap | Seconds added | Running total |
|---|---|---|---|---|
| 3 | 5 | 2 | min(4, 2) = 2 | 2 |
| 5 | 9 | 4 | min(4, 4) = 4 | 6 |
| 9 | none | none | full duration 4 | 10 |

The answer is 10. The loop reads each pair of neighbouring strikes once, so O(n) time and O(1) space.
