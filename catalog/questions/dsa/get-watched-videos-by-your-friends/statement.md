There are `n` people, numbered from `0` to `n - 1`. Person `i` has watched the videos in `watched_videos[i]` and is friends with the people in `friends[i]`. Friendship goes both ways.

You are person `id`. Someone is `level` friendships away from you when the shortest chain of friends from you to them has exactly `level` friendships. People closer than that, or farther away, do not count.

Return the videos watched by the people exactly `level` friendships away, each video once.

- Order them by how many of those people watched them, fewest first.
- A person who lists the same video more than once counts once for it.
- Videos with the same count go in string order. Names are case-sensitive, and capital letters come before small ones.
- If nobody is exactly `level` friendships away, return an empty list.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= n <= 100`
- `1 <= watched_videos[i].length <= 100`
- Each video name has between 1 and 8 letters.
- `0 <= friends[i].length < n`
- Nobody is their own friend, and no friend is listed twice.
- `0 <= id < n`
- `1 <= level < n`
