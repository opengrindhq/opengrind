## Play every move

The gifts keep growing, and the same candies go back and forth. So it's hard to see who comes up short first.

The simplest way is to play the game. Keep what each player holds, whose turn it is and the move number. If the player to move has enough, move the candies and pass the turn. Otherwise that player loses.

The picture below plays the first example, piles of 3 and 5. Watch the small grid: it records what each player kept after each gift.

<figure data-figure="every-move"></figure>

This is correct, because it follows the rules exactly. But it plays about two moves for every candy in the smaller pile. Two piles of a billion take 2 billion moves. That is O(min(x, y)) time and O(1) space, which is too slow.

The small grid holds a clue. The first player kept 2, then 1, then 0. The second kept 4, then 3, then 2. The gifts grow, yet each turn costs its player just one candy.

## Compare the piles

Why one candy? Take move 5. The player to move has just been given 4 candies on move 4. They can hand those 4 straight back. Only the fifth candy has to be their own.

**Every move gives back what just arrived, plus one candy of your own.** Call the candies that go back and forth the pot. It grows by one on each move, and the player who moves pays for it.

The picture below plays the same six moves this way. Watch the two outer rows: each move crosses out exactly one candy.

<figure data-figure="pot"></figure>

So the first player can make exactly `x` moves, and the second exactly `y`. The sizes of the gifts don't matter. The game is a race to see whose own candies last longer.

With 3 against 5, the first player ran out first. In the second example the first player owns 7 and the second owns 4. The picture below shows who is stuck this time.

<figure data-figure="first-has-more"></figure>

### Equal piles

A tie needs care, because the players don't run out at the same moment. The picture below starts with 4 candies each.

<figure data-figure="tie"></figure>

After 8 moves, both have used up their own candies. The first player has to move next, so the first player loses. Returning `x >= y` gets this wrong on `tie-trap`.

So the first player wins only when `x > y`. That comparison is the whole solution.

### Why it's always right

The first player's turns are moves 1, 3, 5 and so on. After `x` of them they have nothing of their own, so they are stuck on move `2x + 1`. The second player's turns are the even moves, so they are stuck on move `2y + 2`.

The earlier of the two ends the game. The first player wins when `2y + 2` is smaller than `2x + 1`. For integers, that is the same as `x > y`.

### Cost

One comparison takes O(1) time and O(1) space, however large the piles are.
