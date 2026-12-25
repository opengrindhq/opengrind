## Try every number of stones and test whether it is a square

You choose a move, then the other player does the same to you. A move that looks good now may hand them the win. So how do you judge a move without playing out the whole game?

Start from the end. With 0 stones, the player to move can't move, so that player loses. Call 0 a losing size.

Now take any other size. Each move leaves a smaller pile, and the other player is the one to move from it. If some move leaves them a losing size, we make that move and win. If every move leaves them a winning size, we lose.

So a size depends only on smaller sizes. Settle them in order from 0 to `n`, and write down each answer as `true` or `false`. Every size we look back at is then already settled.

The simplest way to list the moves from size `i` is to test every number from 1 to `i` and keep the squares. The picture below does this for 7 stones. Watch the grid: each step fills one column with tests, and few of them are squares.

<figure data-figure="every-number"></figure>

It is correct, because every legal move is tried. But the tests add up to 1 + 2 + … + `n`, about 5 billion for 100,000 stones. That is O(n²) time, which is too slow, and O(n) space for the answers.

## Stop at the first square that reaches a losing pile

Two kinds of work can go. The numbers that aren't squares were never moves, so step straight through 1, 4, 9 and so on. And one winning move is enough: once a square leaves the other player a losing size, this size wins, whatever the other squares do.

The picture below runs this on 9 stones. An arrow goes to each size a tried move leaves. We stop at the first one that says `false`.

<figure data-figure="first-stop"></figure>

Sizes 6 and 8 stop after taking 1, so taking 4 is never tried. Sizes 5 and 7 have to try every square that fits, because a size loses only when all its moves fail.

Settling small sizes first and reusing their answers is called dynamic programming.

### Why the biggest square can lose

It is tempting to skip all this and always take the biggest square that fits. The picture below plays that rule on 8 stones.

<figure data-figure="biggest-take"></figure>

Size 8 wins, but only by taking 1. That leaves 7, which loses. How many stones a move takes says nothing about who wins. What matters is the size it leaves.

### Why nothing is missed

A size is marked `true` only when we have found a move that wins. It is marked `false` only after every square that fits has failed. So each answer is right as long as the smaller ones are, and size 0 is right by the rules.

Watch the limit on the squares. Going past `i` asks about a pile with fewer than zero stones. In Python that reads from the end of the list, with no error. On 34 stones that slip returns `true`, but the answer is `false`.

### Cost

At most √i squares fit in a pile of `i`. So there are `n` sizes with at most √n squares each, which is O(n√n) time. Stopping early saves more: for 100,000 stones, about 5 million squares are tried in all. The answers for all sizes take O(n) space.
