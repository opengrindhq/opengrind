## Play out every line

A square looks harmless until you know what the other player will do from where you land. So we can't judge a square by itself. We judge it by the squares its jumps reach.

Start from the end of the game. A player with no legal jump loses, so a square with no legal jump is a losing square. Every other square follows one rule:

- It wins if at least one jump lands on a losing square. We take that jump, and the other player is the one in trouble.
- It loses if every jump lands on a winning square. Whatever we pick, the other player wins.

The code asks that question of each landing square, and each of those asks about its own. The picture below judges (5, 2). Watch the answers come back from the bottom.

<figure data-figure="every-line"></figure>

This is correct, because the rule covers every legal jump. The trouble is the repeats. Here only (1, 2) is judged twice. From (15, 15) the same code makes 339,110 calls to judge at most 225 squares.

With up to 4 jumps a turn, the calls can grow exponentially with the length of the game.

## Remember each square

Who wins from a square depends only on where the counter stands and that it is your turn. How it got there doesn't matter. So one answer for each square is enough, and we can write it down.

The picture below judges (5, 2) again on a corner of the board. Watch (3, 1): it needs (1, 2), which is already written, so it reads the answer.

<figure data-figure="remember"></figure>

This is recursion with memoization, which means keeping each answer the first time it is worked out. Keep "not worked out yet" apart from "loses". If both are stored as false, every losing square is judged again each time.

There are 225 squares with at most 4 jumps each. After that, each query is one read. That is O(T) time for `T` queries, plus a fixed amount for the board.

## Fill the board in order of x + y

Look at what a jump does to `x + y`. Two jumps change it by -3 and two by -1. It always gets smaller, so the counter can never come back to a square.

So we can drop the recursion. Take the squares in order of `x + y`, smallest first. When we reach a square, every square it can jump to is already filled.

The picture below writes `x + y` in each square of a corner of the board. Follow the four jumps from (4, 4). Then see which squares are filled by the time we reach it.

<figure data-figure="by-sum"></figure>

At each square, look at up to four answers already on the board. If one of them says "loses", write "wins" here. Otherwise write "loses". Squares with no legal jump need no special case: they find no losing square, so they lose.

This is dynamic programming: solve the small cases first and build each larger one from them.

### Why the order matters

It is tempting to fill one column at a time. But one jump goes a column to the right, to a square that isn't filled yet. An empty square reads as "loses", so the square looks like a win when it isn't. On the test `column-probe`, that order says First wins from (1, 5) and (1, 6). Both answers are Second.

### Cost

Filling the board takes 225 squares times 4 jumps, the same for any input. Each query is then one lookup, so the time is O(T). The board has a fixed size, so apart from the answers the space is O(1).

### The pattern

Print the full board and the same block of 4 by 4 answers repeats. A square loses exactly when `x` and `y` both leave a remainder of 1 or 2 when divided by 4. That gives a one-line answer with no board at all. In an interview, build the board first: it is how you find the pattern and how you check it.
