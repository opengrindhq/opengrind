## Table of best margins over every stretch of the row

Each turn uncovers a pile for the other player. So the end that looks best now can be the one that loses the game.

The picture below plays the last example, `[5, 9, 3, 4]`, with both players always taking the larger end. Watch what the first turn does to the 9.

<figure data-figure="larger-end"></figure>

A turn has to be judged by what it leaves. We could play out every game, but each turn has two choices. With 500 piles that is far too many games.

Many of those games pass through the same rows, though. Whatever has been taken, what's left is always one unbroken stretch of the row. How the players got there doesn't change how to play on from it. So we solve each stretch once.

For each stretch, keep the **margin**: how many stones ahead the player to move can finish, counting only that stretch. That player has two choices. Either way they take a pile, and then the other player moves first on the rest. So a choice is worth its pile minus the other player's margin on the rest. Keep the larger of the two.

A stretch reads only stretches one pile shorter, so fill the short ones first. The picture below does that. Watch the blue and orange cells: they are the two margins being subtracted.

<figure data-figure="margins"></figure>

One margin is below zero. On 5, 9, 3, whoever moves first ends one stone behind. That is why the first player hands over that stretch, by taking the 4.

The first player wins when the margin of the whole row is above zero. Filling answers for stretches from short to long is called interval dynamic programming.

### Cost

There are about `n²/2` stretches, and each takes two subtractions, so this is O(n²) time. The table takes O(n²) space. For 500 piles that is about 125,000 stretches, which is quick.

## Take the heavier group of positions

The table finds the best play. The question only asks who wins, and for that the first player has a simple plan.

Number the piles from 0 and split them into two groups: even positions and odd positions. The first player can collect every pile of whichever group they choose. The picture below tints the two groups and tries both replies the second player has.

<figure data-figure="two-groups"></figure>

### Why it always works

The row starts with an even number of piles, so its two ends are in different groups. The first player takes the end from the group they want. Now an odd number is left, and both ends are in the other group.

So the second player must take from that other group. The pile behind it belongs to the first player's group, and it is now at an end. The first player takes it, and the second player is stuck again. This repeats until the row is empty.

The total is odd, so the two groups can't hold the same. The first player picks the heavier one before the first turn, and it holds more than half the stones. Whether a position is even or odd is called its parity.

That means the answer is `true` for every row the question allows. A bare `return true` passes, but only with this argument behind it. The code adds up the groups, so the reason stays visible.

The plan must be free to use either group. Always counting the even positions returns `false` on `[1, 1, 1, 1, 1, 2]`, where the odd positions hold 4 stones to 3.

The plan proves a win, but not always the biggest one. On `[7, 1, 4, 2, 9, 3, 5, 8]` the groups differ by 11, and the table finds a margin of 13. If the question asked for the margin, or allowed an odd number of piles, you would need the table.

### Cost

One pass adds up the piles, so this is O(n) time. It keeps two totals, so it is O(1) space.
