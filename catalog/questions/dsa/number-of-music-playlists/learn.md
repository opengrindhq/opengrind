## Pattern

A count that grows one play at a time, tracked by how many different songs have been used so far.

## Key insight

After each play, only two numbers matter: how many plays there are, and how many distinct songs have been used. A new play is either a fresh song, with one choice for each unused song, or a replay. A replay has exactly (distinct songs used) minus k choices. A table of those counts gives the answer.

## Questions that lead there

1. After one play, what do you know? After two?
2. Does the number of ways to continue depend on which songs were used, or only on how many?
3. If you replay a song, which songs are off limits to it? Think about the k most recent distinct songs.
4. Can you build the count for one more play from the counts for one fewer play?
5. Which corner of the table holds the answer?

## Traps

- **Ignoring the replay rule.** Ask what stops a song from playing straight after itself when k is 1. Let them run `tight-spacing`.
- **Off by one in the rule.** Ask how many other songs must come up before a replay, exactly. Let them run `one-gap-trap`.
- **Listing every playlist.** Ask how many playlists there are when goal is 100. Let them check `wide-large`.

## Prerequisites

- Counting with multiplication and addition.
- Filling a table where each cell depends on cells before it.
