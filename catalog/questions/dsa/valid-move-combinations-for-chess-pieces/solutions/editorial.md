## Try every combination and check each second

Listing where one piece can go is easy. The hard part is that all the pieces move at once, so whether a choice is good depends on every other choice.

The board is small, though, and there are at most four pieces. So first ask how many combinations there can be.

### What one piece can pick

A piece can stay put, or stop on any square along one of its lines. The picture below follows the third example: bishop A on row 1, column 1, and bishop B on row 2, column 2. Watch the list grow by one line of squares at a time.

<figure data-figure="choices"></figure>

A has 8 choices and B has 10, so there are 8 × 10 = 80 combinations. A rook always has 15 choices, a bishop at most 14 and a queen at most 28. With at most one queen, four pieces have at most 28 × 15 × 15 × 15 = 94,500 combinations. We can afford to try them all.

### What makes a combination fail

Comparing the final squares is not enough. A piece stands on every square along its way, and it may meet another piece there. The picture below watches one combination.

<figure data-figure="one-combination"></figure>

So for each choice, store its path: the square the piece stands on at seconds 0 to 7. Once the piece arrives, its last square repeats. Then checking a second is simple. Read that second's square from every path, and see whether two are the same.

Two pieces that trade squares are different. They pass each other between two seconds, and the statement counts whole seconds only.

<figure data-figure="swap"></figure>

### Check them all

Fix a choice for every piece but the last, then go through the last piece's choices. For each combination, find the first second at which two pieces share a square, or 0 if they never do. The combinations with 0 are the answer.

The picture below does this for the third example. Each step fixes one choice of A and fills a row, with a cell for each choice of B.

<figure data-figure="all-combinations"></figure>

Below the first row, the red cells form a staircase. The further A goes, the more of B's stopping squares it runs through. The green cells add up to 51.

### Why it is correct

Every combination is checked once, so none is missed or counted twice. The check compares the squares at every whole second until the last piece arrives. After that nothing moves, so no new clash can appear.

The usual slip is to compare only the final squares. On `pass-through-rooks`, two rooks stand on row 1, at columns 1 and 3. That check returns 217, but the answer is 189. It misses every trip where one rook runs through the other.

A second slip is to treat a rook or bishop as blocked by the piece in front. Here the piece in front may move away in time, as B did after one second.

### Cost

With `p` pieces and at most `c` choices each, there are up to `c^p` combinations. Each check looks at up to 7 seconds and compares every pair of pieces, so the time is O(c^p × p² × 7). For four pieces that is at most about 4 million comparisons. The stored paths take O(p × c × 8) space.
