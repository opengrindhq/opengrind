## Check every pair

Any two songs at positions `i < j` form a pair. Add their durations and test whether the sum is a multiple of 60. Counting every pair that passes is correct. With 60,000 songs there are about 1.8 billion pairs, so this is O(n²) time and O(1) space.

## Tally each leftover

Only the leftover after dividing by 60 matters. Two songs add up to a multiple of 60 exactly when their leftovers add to 60, or when both leftovers are 0. So for each song, the number of earlier partners is the tally of the leftover that completes it.

Keep 60 tallies. For each song, add the tally of its partner's leftover to the total, then add this song to its own tally. Each song costs one lookup and one update, so the time is O(n). The table is always 60 long, so the space is O(1).

Walkthrough on `time = [45, 15, 75, 5, 25, 35]`:

| Song | Leftover | Partner leftover | Tally found | Total |
|---|---|---|---|---|
| 45 | 45 | 15 | 0 | 0 |
| 15 | 15 | 45 | 1 | 1 |
| 75 | 15 | 45 | 1 | 2 |
| 5 | 5 | 55 | 0 | 2 |
| 25 | 25 | 35 | 0 | 2 |
| 35 | 35 | 25 | 1 | 3 |

The answer is 3. The pairs are 45 with 15, 45 with 75, and 25 with 35.
