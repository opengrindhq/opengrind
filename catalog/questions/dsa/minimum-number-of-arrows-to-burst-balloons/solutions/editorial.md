## Sort by right end and shoot at each new end

Sort the balloons by their right end. Walk through them in that order. Keep the position of the last arrow. When a balloon starts after that position, it needs a new arrow, so shoot it at the balloon's right end. A balloon that starts at or before the last arrow is already burst.

Shooting at the earliest right end is the best choice. A shot there reaches every balloon that starts early enough. A shot further right would miss the balloon that ends first. A shot further left could only reach balloons that start even earlier, and the shot at the end reaches all of those too.

Walk through the first example, `[[3,9],[0,4],[6,12],[11,15]]`. Sorted by right end, the order is `[0,4]`, `[3,9]`, `[6,12]`, `[11,15]`.

- `[0,4]`: no arrow yet, so shoot at 4. That is one arrow.
- `[3,9]`: starts at 3, which is at or before 4. It is burst.
- `[6,12]`: starts at 6, which is after 4. Shoot at 12. That is two arrows.
- `[11,15]`: starts at 11, which is at or before 12. It is burst.

The answer is 2.

The sort costs O(n log n) time. The pass after it is O(n). Beyond the sort, the space is O(1).

## Shoot at the earliest end, scanning every time

The same shot can be found without sorting. Find the smallest right end among the balloons still left, shoot there, and drop every balloon that the shot bursts. Repeat with what is left. The shot is always the earliest unburst end, so the result is the same as the sorted version.

Each round scans all the remaining balloons, so the time is O(n^2) in the worst case. With up to 100,000 balloons, that is too slow for the largest tests.
