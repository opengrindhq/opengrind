## Try every pair on every turn

A pair with a big gcd is worth more on a late turn. But saving it leaves worse numbers for the early turns, so no single choice is clearly right.

The safe way is to play every game. On each turn, try every pair still left. Score it, then add the most that the numbers left over can earn.

The picture below plays the second example, `[8, 12, 9, 6]`. Each row of the grid is one game. Watch how a row fills: its second turn is worked out first, then added to its opening.

<figure data-figure="every-order"></figure>

The best game opens with 8 and 9, which score only 1. That saves the gcd of 6 for turn 2, where it counts twice. Taking the biggest gcd first gives 6 + 2 = 8, well short of 13. The test `biggest-gcd-first` catches the same mistake.

This is correct, because no game is skipped. But 14 numbers can be paired off in 681,080,400 orders. For `2n` numbers that is O((2n)! / 2^n) time. Each turn keeps its own list of the numbers left, so the lists take O(n²) space.

## Best score for every set of removed numbers

Say the first two turns remove 8, 12, 9 and 6 from a longer list. The six games above are the six ways to do that. They score differently, but they leave the same numbers.

The next turn is the same too. Two numbers go each turn, so the turn number is half the count removed, plus one. So all six games have exactly the same choices from here on, and only the best of them can lead to the best total.

That means we need one number for each set of removed numbers: the best score that reaches it.

In the picture below, each set has a box. The orange box is the set we play on from, and an arrow leads to the set one pair larger. Watch the last box: six games arrive, and it keeps only the best.

<figure data-figure="removed-sets"></figure>

### Storing a set as a number

Give each position in `nums` one bit. The bit is 1 once that number is removed, so a whole set fits in one integer, called a bitmask. For four numbers, `0` means none gone and `15`, all four bits set, means all gone.

Removing a pair turns on two bits, which always makes a larger integer. So we go through the masks from `0` upwards. Every way into a set comes from a smaller mask, so its score is final before we play on from it.

This is dynamic programming over subsets, or bitmask DP. The full mask holds the answer.

### Why nothing is missed

Every game is a path from the empty set to the full one, and we try every pair from every set a game can reach. A score is dropped only when a better one stands at the same set. Whatever the dropped game could do next, the better one can do too, and end higher.

One trap is the turn number. It comes from how many numbers are gone, never from the position of the pair in the loops, and it starts at 1. Starting at 0 makes the first pair worth nothing, and `two-equal-pairs` returns 6 where 16 is right.

### Cost

There are `2^(2n) = 4^n` masks for `2n` numbers, and each tries at most O(n²) pairs. That is O(4^n · n²) time, counting each gcd as one step, and O(4^n) space. For 14 numbers there are 16,384 masks. Half have an odd count and are skipped at once.
