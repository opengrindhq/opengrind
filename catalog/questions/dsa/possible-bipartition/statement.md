There are `n` people, numbered from `1` to `n`. You must assign every one of them to a room, and the two rooms may hold any number of people, including none. Some people have a known conflict with others, and two people in conflict cannot share a room.

The array `dislikes` records these conflicts. Each entry `[a, b]` says that persons `a` and `b` are in conflict. Every conflict is listed at most once.

Return `true` if such an assignment exists, and `false` otherwise.

## Constraints

- `1 <= n <= 2000`
- `0 <= dislikes.length <= 10^4`
- `dislikes[i].length == 2`
- `1 <= a < b <= n` for each pair `[a, b]`
- All pairs in `dislikes` are different.
