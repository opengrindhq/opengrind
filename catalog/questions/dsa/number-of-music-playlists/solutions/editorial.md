## Try every playlist

The rule on replays looks back over the plays so far. So each choice seems to depend on the whole playlist before it.

The simplest way is to build every playlist, one play at a time. At each point, try every song. A song not played yet is always allowed. For a replay, count the different songs since its last play, and skip it if there are fewer than `k`. When the playlist has `goal` plays, count it if all `n` songs are in it.

The picture below does this for 3 songs, 3 plays and `k = 1`. Each step finishes one playlist. Green ones count, and crossed ones miss a song.

<figure data-figure="every-playlist"></figure>

It is correct, because every allowed playlist is built once and checked against both rules. But the number of playlists can grow like `n^goal`. Ten songs and 100 plays with `k = 0` would mean 10^100 of them.

Each playlist takes about `goal` work to copy and check, so time is O(goal · n^goal). Up to `goal` unfinished playlists are held at once, each with its own copy, so space is O(goal²).

## Table of plays and distinct songs

Look at the rows again. After any two plays, there was one replay and one new song to choose from. Which songs came first made no difference, so we don't need to keep them.

The next picture shows why, with 5 songs and `k = 2`. Watch the line of songs already played, latest first.

<figure data-figure="next-song"></figure>

So after some plays with `j` different songs in them, the next play has two kinds of choice:

- **A new song:** `n - j` choices.
- **A replay:** `j - k` choices, or none when `j` is `k` or less.

Only the number of plays and the number of different songs matter. Let `ways[i][j]` count the playlists of `i` plays that use exactly `j` different songs. Its last play is one of the two kinds:

- It is new. Before it, the playlist had `j - 1` songs, so `n - (j - 1)` were unused. That gives `ways[i-1][j-1] × (n - j + 1)`.
- It is a replay. The playlist already had all `j` songs. That gives `ways[i-1][j] × max(j - k, 0)`.

Add the two. The picture below fills the counts for 3 songs, 5 plays and `k = 1`. Blue is the box for a new song last, and orange the box for a replay last.

<figure data-figure="fill"></figure>

The answer is `ways[goal][n]`: all the plays, and all the songs. Keeping counts for smaller cases and building on them is called dynamic programming.

### Why it's correct

Every playlist's last play is either that song's first play or a replay. It is never both, so no playlist is counted twice. Take the last play off and a shorter playlist that keeps the replay rule is left, so none is missed.

The replay count is where mistakes happen. Using `j` ignores the rule: `n = 2`, `goal = 4`, `k = 1` gives 14 instead of 2. Using `j - k - 1` is one too strict: `n = 3`, `goal = 5`, `k = 1` gives 6 instead of 42. And without `max`, `j - k` can go below zero and take playlists away.

Take the remainder at every box. The counts grow far past 64 bits, as 30 songs in 30 plays already do.

### Cost

There are `goal` rows of up to `n` boxes, and each box takes constant work. That is O(n · goal) time and O(n · goal) space. Each row reads only the one above it, so one row is enough if you fill it from right to left. That makes the space O(n).
