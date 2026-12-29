## Pattern

Who can reach whom in a graph, for every pair. Fill a table of true or false, letting each node take a turn as the middle of a chain. This is the transitive closure, filled by Warshall's algorithm.

## Key insight

A rank is known exactly when the players ahead and the players behind add up to everyone else. To find them all, join chains: whoever is ahead of a middle player is also ahead of everyone behind that player.

## Questions that lead there

1. Show `question`. Which player do you think is last? How can you be sure, when that player played only one match?
2. What if we only trust the matches themselves? Show `only-met`, then step through it. Which ranks does it miss?
3. Player 3 beat 2, and 2 beat 1. What does that tell you about 3 and 1?
4. We want to know this for every pair. What could we write down, and what is true in it before we do any work? Show `middle-turns` at its start.
5. Take one player as the middle. Which cells say who is ahead of it, and which say who is behind it? Step through `middle-turns`.
6. On player 3's turn, 0 goes ahead of 1, three matches away. Why was joining two halves enough?
7. The table is full. How do you tell from it that one player's rank is known? Show `count-placed`, then step through it.
8. Players 0 and 4 each fall one short. What single match would settle both?
9. What if we pick a pair first and then try every middle for it? Try the pair 0 and 1 by hand.

## Traps

- **Counting only the matches.** Ask: "Player 0 beat 1, and 1 beat 2. Where does 0 stand against 2?" Let them run `chain-three`.
- **Counting only the players someone is ahead of.** Ask: "One player lost to everybody. Do we know their place?" Let them run `two-players`.
- **Ignoring who won.** Following a match in either direction links players who were never compared. Ask: "Two players both lost to 0. Which of the two is ahead?" Let them run `star-top`.
- **Putting the middle player in the innermost loop.** Ask: "When you try the pair 0 and 1, do you know yet that 3 is ahead of 1?" Let them run `example-4`.

## Prerequisites

- Graphs as nodes and arrows.
- A table with a row and a column for each node.
- Nested loops.
