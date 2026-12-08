## Try each speed from the bottom

Start at speed 1 and go up. For each speed, find the arrival time: each ride but the last rounds up to a whole hour before the next one leaves, and the last ride takes its exact time. The first speed that arrives in time is the answer. This is correct, but the answer can be large, and each speed costs a pass over every ride. With 100,000 rides and an answer near 100,000, that is about 10 billion steps, so it is too slow.

## Search the speed

If a speed gets you there on time, any faster speed does too. So the speeds that work form a range that runs from the answer up to 10^7. Binary search finds where that range starts: guess the middle speed, check it, and keep the half that holds the answer. The search over 1 to 10^7 takes about 24 checks.

Each check is one pass over the rides. For a speed `v`, let `whole` be the sum of `ceil(dist[i] / v)` over every ride but the last. The arrival time is `whole + dist[last] / v`. To avoid decimals, compare in hundredths: `100 * (whole * v + dist[last]) <= hour100 * v`, where `hour100` is the hour times 100.

On example 1, `dist = [2, 4, 3]` and `hour = 3.5`:

| Speed | Whole hours for rides 1 and 2 | Last ride | Arrival | On time? |
|---|---|---|---|---|
| 3 | 1 + 2 = 3 | 3 / 3 = 1 | 4 | no |
| 4 | 1 + 1 = 2 | 3 / 4 = 0.75 | 2.75 | yes |

Speed 4 is the smallest that arrives in time, so the answer is 4. The search does O(n log M) work with M = 10^7 and uses O(1) extra space.
