## Pattern

Counting by the last choice. Build the count for one more play from the counts for one play fewer.

## Key insight

The k songs played latest are too recent, whichever they are, and every other played song may return. So the choices for the next play depend only on how many different songs have been played, not on which ones.

## Questions that lead there

1. Show `question`. In the second playlist, how many other songs play before song 2 comes back? How many does it need?
2. How would you count the playlists with no cleverness at all? Show `every-playlist`, then step through it. Why is a playlist crossed out?
3. How many playlists could there be with 10 songs, 100 plays and k = 0?
4. Compare the rows of that picture. After its first two plays, how many replays and how many new songs can each start add? Does it matter which songs it holds?
5. Show `next-song` up to the songs in line. How many other songs have played since each one? Which can't return yet? Now show the rest.
6. With j different songs played, how many replays are there? How many new songs? What if j is k or less?
7. So which two numbers do you need to remember about a playlist?
8. What can the last play of a playlist be? What did the playlist look like before it, in each case?
9. Show `fill` and step through it. Which two boxes does each box read, and what is each multiplied by? Why does two plays with one song give 0?
10. Which box holds the answer, and why that one?

## Traps

- **Ignoring the replay rule.** Multiplying replays by j lets a song follow itself. Ask what may come after song 1 when k is 1. Let them run `tight-spacing`.
- **One song too strict.** Using j - k - 1 asks for one more song than the rule does. Let them run `one-gap-trap`.
- **Letting j - k go below zero.** A negative number of choices takes playlists away from the count. Ask how many replays there are with 1 song played and k = 3. Let them run `tight-gap-long`.
- **Forgetting the remainder.** The counts pass 64 bits. Let them run `overflow-factorial`.
- **Listing every playlist.** It is right, but it never finishes for long playlists. Let them run `few-large`.

## Prerequisites

- Multiplying the number of choices at each step, and adding separate cases.
- Filling a grid where each box reads boxes filled before it.
- Taking a remainder at every step without changing the final remainder.
