A platform has `n` videos. Video `i` was made by `creators[i]`, has the id `ids[i]` and has `views[i]` views. Ids can repeat: two videos with the same id still count as two videos.

A creator's popularity is the total number of views across all their videos.

Find every creator with the highest popularity. For each one, report the id of their most-viewed video. If several of their videos tie for the most views, report the id that comes first in alphabetical order. A shorter id comes before a longer one that starts with it, so `ab` comes before `abc`.

Return a list of `[creator, id]` pairs, in any order.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `n == creators.length == ids.length == views.length`
- `1 <= n <= 10^5`
- `1 <= creators[i].length, ids[i].length <= 5`
- `creators[i]` and `ids[i]` use only lowercase English letters.
- `0 <= views[i] <= 10^5`
