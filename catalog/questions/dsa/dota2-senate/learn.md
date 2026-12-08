## Pattern

Two lines of competitors, and the front of each line settles the next pairing.

## Key insight

Between two opposing senators, the one who acts first wins: he bans the other before the other can act. So only the front of each party's line matters. The winner is sent back to the end of his line, so he waits behind everyone already queued.

## Questions that lead there

1. Between two senators of different parties, which one decides the pairing, and why?
2. Does the outcome depend on how many senators each party has, or on where they sit?
3. Once a pairing is decided, which senator still has something to do, and when does he act next?
4. If the winner goes back in line at his old position, whose turn does he take, and is that fair to the senators who were already waiting?
5. What does each party's line look like after many rounds, and how do you tell which party has someone left?

## Traps

- **Counting the parties.** Equal numbers still have a winner, and the order decides it. Let them run `count-trap`.
- **Putting the winner back at his old position.** He then acts before senators who were waiting longer. Let them run `index-trap`.
- **Simulating every round on the largest input.** It is correct but far too slow. Let them run `skew-max`.

## Prerequisites

- Queues: taking from the front and adding to the back, both in constant time.
- Comparing positions in a string to tell who acts first.
