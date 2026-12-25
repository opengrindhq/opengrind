## Try every line of play

A turn can't be judged by what it gains, because it also decides what the other player can reach. The tempting rule is to take the biggest block on offer. The picture below plays it for both players on the fourth example.

<figure data-figure="biggest-block"></figure>

So we have to look past the gain. Call the first player Alice and the second Bob. One number says how a game ends: the **lead**, which is how far ahead the player to move finishes. A lead below zero means that player ends behind.

Say a player takes some piles. The other player now moves first on the rest, and has a lead of their own there. That lead counts against the first player. So a choice is worth its gain minus the other player's lead on the rest.

The simplest way to know that lead is to try every choice, then every reply, down to the end of the row. The picture below does this on the third example. The purple place is the one being worked out, and the blue one is where the choice leads. Watch the two orange places. Both start from pile 2.

<figure data-figure="every-game"></figure>

It is correct, because each player keeps the best of all their choices. But each pile has up to three choices, so the time is O(3^n) at most. Forty piles already take billions of calls. The space is O(n), for the calls waiting on the longest line of play.

## Remember answers while recursing

The best lead from a pile depends only on the piles still there. It doesn't matter who took the others, or how. So work out each pile once, and write its lead in a box.

The picture below runs the second example. The purple piles are the ones taken, and the blue box is the other player's lead on the rest. When a pile comes up again its box is already filled. It is orange, and nothing grows under it.

<figure data-figure="memo"></figure>

Remembering answers this way is called memoization. There are `n` piles with at most three choices each, so it takes O(n) time and O(n) space.

One problem is left. The first call waits for the second, which waits for the third, all the way to the end. A row of 50,000 piles needs 50,000 calls open at once, and many languages can't hold that many by default.

## Fill the table from the end

Each lead reads only the next three boxes to its right. So start at the last pile and walk back. Every box is then final before anything reads it, and no recursion is needed. Solving small pieces first and building on them is called dynamic programming.

For pile `i`, taking `take` piles is worth their total minus `lead[i + take]`. Keep the largest of the choices that fit in the row.

The picture below fills the leads for the fourth example, where the biggest block lost. Each arrow comes from the box a choice leads to, and the orange piles are the best ones to take. Watch pile 1. Its lead is below zero, which is why Alice wants to leave Bob there.

<figure data-figure="from-the-end"></figure>

Alice's best first turn takes only the 4, the smallest gain she could make. The answer is the sign of the first box: above zero is Alice, below zero is Bob, and zero is a tie.

The code also keeps `rest[i]`, the total of the piles from `i` to the end. The total of a block is then one subtraction, `rest[i] - rest[i + take]`.

### Why it is correct

From each pile, every allowed choice is compared. Each is charged with the other player's best reply, which is already known. The two scores always add up to the same total, so finishing as far ahead as possible also means a win whenever one exists, and a tie otherwise if it can be had.

Two slips are common. Adding the other player's lead treats Bob's gain as Alice's. On `[-4, 0, -4]` that gives Bob, but the answer is a tie. Returning Alice for a lead of zero fails on the same row.

### Cost

Each pile compares at most three choices, so the time is O(n). The two lists hold one entry per pile, so the space is O(n). Only three leads and the block's total are ever read, so keeping just those brings the space down to O(1).
