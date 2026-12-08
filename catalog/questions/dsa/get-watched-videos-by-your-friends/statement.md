Let `n` be the number of people. Every person has an id from `0` to `n - 1`. Person `i` has watched the videos in `watched_videos[i]`, and `friends[i]` lists the people who are friends with person `i`. Friendship goes both ways.

You are person `id`. A person is `level` friendships away from you when the shortest chain of friends linking you to them has exactly `level` friendships. People who are closer than that, and people who are farther away, do not count.

Return the videos watched by the people who are exactly `level` friendships away. Count each video once per person who watched it, so a person who lists the same video more than once still counts once for it. Order the videos by how many of those people watched them, fewest first. Videos with the same count come in ordinary string order. Video names are case-sensitive. If nobody is exactly `level` friendships away, return an empty list.

## Constraints

- `2 <= n <= 100`
- `1 <= watched_videos[i].length <= 100`
- Each video name has between 1 and 8 characters.
- `0 <= friends[i].length < n`
- No person is their own friend, and friendship is symmetric.
- `0 <= id < n`
- `1 <= level < n`
