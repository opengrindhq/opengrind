## Check every position

Height `H` can be anywhere in the row, and the heights aren't in any order. So we can't cut the row in half and look on one side.

The simplest way is to walk from position 0 and compare each height with `H`. The first match is the smallest position. If the walk reaches the end, the answer is -1.

The picture below runs this on the fourth example, where `K` is 3 and `H` is 10.

<figure data-figure="check-each"></figure>

This takes O(N) time and O(1) space. It is correct, but it wastes what each look tells us. The first height is 2, far below 10. The walk still checks the very next position, which can't be 10.

## Jump by the gap

The question gives us one more fact: a height changes by at most `K` from one position to the next. So a height far from `H` needs several moves to get there.

The picture below starts at height 2 and climbs as fast as the rule allows.

<figure data-figure="fastest-climb"></figure>

The gap is 8, and one move closes at most 3 of it. Two moves close at most 6, which is too little. Three moves can close 9, so position 3 is the first that could hold 10.

In general, take the gap `|heights[i] - H|`, divide it by `K` and round up. That is the fewest moves that can close the gap, so jump that far. Then look again, because the real row may have gone another way. This is often called jump search on an array with bounded steps.

The next picture runs the whole walk. Watch how many columns are crossed out without a look.

<figure data-figure="gap-skip"></figure>

The walk looks at five heights and never looks at the other three. Near `H` the jumps shrink to one position, because the next height could be a match.

### Why nothing is missed

Every position we jump over is too few moves away to hold `H`. So when we land on `H`, no earlier position holds it, and this is the first match. The gap ignores direction, so a height above `H` works the same way.

The height at the landing place is not promised to be `H`. It is only the first place where `H` is possible.

### Rounding

Rounding down is a trap. When the gap is smaller than `K`, it gives a jump of 0 and the loop never ends.

Rounding down and adding one looks like a fix, but it jumps too far when `K` divides the gap exactly. On `heights = [2, 7]` with `K = 5` and `H = 7`, it jumps 2 positions and returns -1. The answer is 1.

With integers, `(gap + K - 1) / K` with whole-number division rounds up correctly.

### Cost

Each look takes constant work, and each jump moves at least one position forward. So there are at most N looks: O(N) time, and O(1) space.

The worst case is no better than checking every position. If every height is 4, `K` is 1 and `H` is 5, each jump is one position long. The savings come when heights are far from `H` compared with `K`. There, each look rules out about `gap / K` positions.
