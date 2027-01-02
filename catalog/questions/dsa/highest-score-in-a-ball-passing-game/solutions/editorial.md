## Walk every start

Scoring one start is easy. The trouble is that the ball can be passed 10 billion times, and any of 100,000 players can start.

The simplest way is to follow the ball. Pick a start and set the total to that player's number. Then make `k` passes, adding each player who receives the ball. Do this for every start and keep the highest total.

The picture below walks the first example. Watch the starts after the first one: they make passes that an earlier walk already made.

<figure data-figure="every-start"></figure>

It is correct, because it plays out every game in full. But `n` starts with `k` passes each take O(n × k) time. At the limits that is 10¹⁵ passes, far too many. It keeps only a few numbers, so the space is O(1).

## Double the passes and follow the bits

The next pass depends only on who has the ball. So a stretch that begins with player 0 has the same holders in every walk. We can work out a stretch once and use it many times.

Call a stretch of holders a **block**. For each player, keep two things about the block that begins with them: its score, and who gets the ball right after it. Count holders, not passes: `k` passes make `k + 1` holders.

The picture below shows one walk from the second example. First it is cut into two blocks. Then the longer block is cut in half.

<figure data-figure="cut-walk"></figure>

**Two blocks in a row make one block twice as long.** So we can get long blocks without walking them.

### Double the blocks

A block of 1 is just the player, and the ball goes to `receiver[i]` next. To double a block, take the first block's score. Look up who gets the ball next, and add the score of their block.

The picture below fills in lengths 1, 2 and 4. Follow the colours for the last player.

<figure data-figure="doubling"></figure>

### Pick the blocks with binary digits

Doubling gives lengths 1, 2, 4, 8 and so on. Every number is a sum of some of these, each used at most once. Its binary digits say which: 6 is 110, which is 4 + 2.

So read the digits of `k + 1` from the right. At a 1, every walk adds the current block at its next holder and moves on. Then double the blocks for the next digit.

The picture below runs the second example. Watch the last start's total go from 0 to 6 to 10.

<figure data-figure="add-blocks"></figure>

This method is called binary lifting.

### Why it's correct

The blocks taken have lengths that add up to `k + 1`. Each one begins with the holder right after the block before it. So every holder is counted once, in order, and each start gets its exact score.

The order of the two updates matters. Add the block's score before moving the ball on. The other way round, the score comes from the wrong player's block. The test `all-to-zero` then returns 0, not 4, because every start reads player 0's block.

### Cost

The largest `k + 1` has 34 binary digits. Each digit takes one or two passes over the players, so the time is O(n log k). That is around ten million steps at the limits.

Only the current blocks are kept, never the shorter ones. With each walk's total and next holder, that is O(n) space. The score can reach almost 10¹⁵, so it needs a 64-bit integer.
