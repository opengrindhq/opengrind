## Count the scores above, round by round

A rank is one more than the number of board scores above. Counting is easy. The care goes into what counts, and into not counting it again for every round.

The simple way takes each game score and looks at the whole board. It collects the **different** scores above, then adds one. The picture below runs it on example 1.

<figure data-figure="scan"></figure>

Two near-misses are worth seeing. The first counts every copy of a repeated score. Example 2 has three 7s at the top:

<figure data-figure="every-copy"></figure>

Tied players share a rank, so three 7s take one place. The second near-miss counts a board score that equals the game score:

<figure data-figure="tie-above"></figure>

A tie is not above. The test must be `x > s`, not `x >= s`.

The count is right, but it reads the whole board again for every round. That is O(n·m) for `n` board scores and `m` game scores. At the limits, 10,000 board scores and 1,000 rounds make 10 million looks. That is fine here, and slow if both lists grow. The set of different scores takes O(n) space.

## Pass each board score once

Both lists are sorted, and the first approach never uses that. The game scores never fall. So once a game score has reached a board score, no later game score can be below it. That board score is **passed**, and nobody needs to look at it again.

First drop the repeats. Equal scores stand side by side on a sorted board, so comparing with the last score kept finds them all.

<figure data-figure="repeats"></figure>

Now keep `above`, the number of different scores not passed yet. It starts as all of them. Each game score passes board scores from the lowest up, until it meets one that is higher. Its rank is `above + 1`.

In the picture below, watch the crossed boxes grow. Each one is a look that the first approach made and this one skips.

<figure data-figure="pass"></figure>

Keeping one position in each sorted list, and only ever moving it forward, is called **two pointers**.

### Why the count is right

Every passed score is at or below the current game score, because an earlier or current game score reached it. The first score not passed is above it. Every score to its left is higher still, so those are above too. So `above` counts exactly the right scores.

### The traps

- **Stopping at a tie.** The loop passes a board score with `<=`. With `<`, the test `equal-score-trap` gives 4, 3, 2 in place of 3, 2, 1.
- **Keeping the repeats.** Without the first step, a board of two equal top scores takes two places. The test `value-limits-top` then gives 3 in place of 2.
- **Running off the board.** A game score can pass everything, as 95 does. The loop checks `above > 0` before it reads the board, and the rank is 1.

### Cost

Dropping the repeats reads each board score once. After that, each look either passes a board score for good or ends a round. So there are at most `n + m` looks, and the time is O(n + m). The list of different scores takes O(n) space.
