## Pattern

A two-player game small enough to play out in full. Score the ends, then work back, with one player taking the largest score and the other the smallest.

## Key insight

The end of a game is easy to score: the first player's nodes minus the second player's. Every earlier position takes its score from the positions one claim later. The player who moves picks the one that suits them. The same position always has the same score, so work it out once.

## Questions that lead there

1. Show `question`. The second player holds the middle. What can you reach after your first claim?
2. In a line of three nodes with the second player at one end, where would you claim first? How would you prove it?
3. When can you say for certain who is ahead? What number would you write down there?
4. Show `play-out`, then step through it. What happens when the second player has no free node to claim?
5. After a pass, is the game over?
6. Now the second player has two replies. Which one should you expect? Show `both-choose`, then step through it up to that box.
7. The same nodes can be claimed in another order. What decides how the game goes on from there?
8. So what must you store with each answer?
9. The best first claim ends 2 to 2. What do you return?
10. Each node is in one of three states. In how many ways can eight nodes be shared out, at most?

## Traps

- **Ending the game at the first pass.** The other player may still have nodes to take. Let them run `example-4`: stopping at the pass counts 1 to 1 and says false.
- **Counting a tie as a win.** Let them run `tie-path`, where the best first claim ends 2 to 2.
- **Claiming far away from the second player.** It feels safe, but it leaves them the nodes in between. Let them run `example-3` with a first claim on node 4: the second player ends with three nodes to two.
- **Expecting a kind reply.** Ask: "On their turn, which number would they pick?" In the line of four, a first claim on node 3 ends level only if the second player helps.

## Prerequisites

- Recursion, and trying every line of play in a small game.
- Trees given as a list of links.
- Integers as sets of bits: turning a bit on, testing a bit, and combining two sets.
