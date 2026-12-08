There are `n` videos on a platform. Video `i` was made by `creators[i]`, has the id `ids[i]`, and has `views[i]` views. Ids are not unique: two videos may share an id, and each one counts as its own video.

A creator's popularity is the total number of views across all of that creator's videos.

Find every creator whose popularity is the highest. For each of those creators, report the id of their most-viewed video. If several of their videos tie for the most views, report the smallest id in alphabetical order among them.

Return a list of `[creator, id]` pairs, in any order.

## Constraints

- `n == creators.length == ids.length == views.length`
- `1 <= n <= 10^5`
- `1 <= creators[i].length, ids[i].length <= 5`
- `creators[i]` and `ids[i]` use only lowercase English letters.
- `0 <= views[i] <= 10^5`
