## Scan and plant when both sides are free

Walk the row once, left to right. Each empty plot can take a flower only if the plot before it has no flower of its own (the original one, or one planted a moment ago), and the plot after it holds no flower. The ground past either end counts as empty.

Keep one flag: whether the plot just before the current one has a flower now. Plant when the plot is empty, the flag is clear and the next plot is free. A planted flower sets the flag, so the next plot is skipped. Otherwise the flag becomes "this plot has a flower".

Planting as early as possible never costs a later spot. A flower only blocks its neighbour, and the scan already knows that, so no choice needs to be undone.

Take the row `0, 0, 1, 0, 0, 0, 0, 1, 0, 0`. The scan plants at plots 0, 4 and 9:

| Plot | Holds | Free on both sides? | Planted |
|---|---|---|---|
| 0 | empty | yes (ground, plot 1) | yes |
| 1 | empty | no, plot 0 has a flower | no |
| 2 | flower | | |
| 3 | empty | no, plot 2 has a flower | no |
| 4 | empty | yes | yes |
| 5 | empty | no, plot 4 has a flower | no |
| 6 | empty | no, plot 7 has a flower | no |
| 7 | flower | | |
| 8 | empty | no, plot 7 has a flower | no |
| 9 | empty | yes (plot 8, ground) | yes |

Three flowers fit, so the answer is `true` for `n` up to 3.

Each plot is looked at once: O(n) time, O(1) extra space.
