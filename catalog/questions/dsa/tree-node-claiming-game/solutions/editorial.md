## Search every claim order with memoised results

A first claim looks good or bad only once we know the reply, and the reply to that. So how do we judge the first claim without playing on?

We can't, so we play on. With at most 8 nodes, a program can try every claim and every reply until the game ends.

### Score the end, then work back

The end is easy to judge. Count the first player's nodes and subtract the second player's. Call that number the lead.

The picture below plays out the last example: three nodes in a line, with the second player on node 2. Watch the numbers appear at the ends of the game first, then move up.

<figure data-figure="play-out"></figure>

Claiming node 0 lets the second player take the middle. Claiming node 1 shuts them in, so they pass, and the first player takes node 0 as well.

A pass does not end the game. If we stopped there, the count would be 1 to 1, and the answer would be wrong.

### The other player chooses too

On their own turn, the first player picks the claim with the largest lead. The second player wants the opposite, so they pick the smallest. Taking the largest on one turn and the smallest on the next is called minimax.

The picture below has four nodes in a line, with the second player on node 1. Look at the claim on node 3: the second player has two replies, and picks the one that hurts more.

<figure data-figure="both-choose"></figure>

The best first claim ends level, 2 to 2. That is not a win, so the answer is `false`. Testing `best >= 0` instead of `best > 0` gets this one wrong.

### Keep each answer

One box above came up twice. The claims came in another order, but each player ended up holding the same nodes.

What happens next depends only on the position: who holds which nodes, whose turn it is, and whether the other player just passed. How we got there doesn't matter. So keep each answer under its position, and read it when the position returns. This is memoization.

In the small picture it saves one box. Take eight nodes, all joined to node 0, with the second player on node 0. The search makes 22,351 calls without kept answers, and 1,785 with them.

The code holds each player's nodes as one integer, a bitmask. Bit `i` is on when they hold node `i`. The free nodes linked to a player's nodes are then a few bit operations away.

### Why it's correct

At the end of a game the lead is a plain count, so it is right. Every other box takes the best of all the claims open to the player who moves. If the boxes below are right, so is this one. No claim is skipped, so no reply can surprise us.

### Cost

Each node is free, the first player's or the second player's. That makes at most 3ⁿ ways to share out the nodes, or 6,561 for eight. The turn and the pass multiply that by a constant. Each position looks at every node once, so the time is O(n × 3ⁿ). The kept answers take O(3ⁿ) space.
