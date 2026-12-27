One CPU runs `n` processes, numbered from 1 to `n`. Process `i` arrives at time `arrival[i - 1]` and needs `burst[i - 1]` units of CPU time in total. Arrival times can be in any order, and they can repeat.

Time starts at 0. The CPU runs one process at a time, in slices. A slice lasts `quantum` units, or less if the process finishes sooner. A process that still needs time after its slice goes back to waiting. The CPU starts the next slice at once, and it is idle only when no process is waiting.

The CPU always picks the process that started waiting first. A process starts waiting when it arrives, and again after each slice it doesn't finish in. When two start waiting at the same moment:

- Of two that arrive together, the lower number goes first.
- A process that arrives goes ahead of one whose slice has just ended.

<figure data-figure="question"></figure>

Return a list where entry `i`, counting from 0, is the time at which process `i + 1` finishes.

## Constraints

- `1 <= n <= 1000`
- `0 <= arrival[i] <= 10^6`
- `1 <= burst[i] <= 1000`
- `1 <= quantum <= 1000`
