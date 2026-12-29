## Spread out from the target

A ghost can move in endless ways, and we can't try them all. But one plan is hard to beat: go to the target and wait there. So the first thing to know is how many moves each ghost needs to reach it, and how many you need.

A move can be walked back the other way. So one search from the target can measure everyone at once. Start at the target and spread outward. Ring 1 holds the squares one move away, ring 2 the squares two moves away, and so on. This is breadth-first search.

Stop at the first ring that holds a ghost or you. If it holds a ghost, that ghost can be on the target by the time you arrive. If it holds only you, every ghost is farther away than you are.

The picture below runs this on the first example. Watch which ring reaches you, and who else is on it.

<figure data-figure="rings"></figure>

You and ghost 2 are on the same ring. That is a tie, and a tie means you are caught. So the code looks for a ghost before it looks for you.

This is correct but slow. If you need `d` moves, it visits every square up to `d` moves away. That is O(d² + n) time and space for `n` ghosts. With `d` near 20,000, it is about 800 million squares.

## Compare each ghost's distance with yours

The rings only told us one number for each ghost: how many moves it needs. We can get that number without a search.

On an open grid, a move closes one unit of the x gap or one unit of the y gap, never both. So the fewest moves between two squares is the x gap plus the y gap. This is called the Manhattan distance.

So work out your own moves to the target, then each ghost's. If any ghost needs as many as you or fewer, return `false`. Otherwise return `true`.

The picture below does this for the first example. Each step counts one ghost's two gaps as squares, and adds the sum to the list.

<figure data-figure="two-gaps"></figure>

Three sums replace all the rings.

### Why it's correct

A ghost that needs as many moves as you, or fewer, goes to the target and waits. You can never arrive safely, whatever way you take.

Now say every ghost needs more moves than you. Could one still catch you on the way? The picture below shows what that would take, on the third example. Ghost 0 stands on your way to the target.

<figure data-figure="met-on-the-way"></figure>

From the square where you meet, you both have the same moves left. The ghost got there in no more moves than you did. So its whole trip to the target is no longer than yours. A ghost that needs more moves than you can't do that, at any square on your way. Walk straight to the target and none of them can touch you.

### Traps

- **Letting a tie pass.** With `ghosts = [[0, 0]]` and `target = [0, 5]`, the ghost walks beside you the whole way. The answer is `false`.
- **Measuring in a straight line.** With `ghosts = [[3, 2]]` and `target = [0, 5]`, the ghost is about 4.2 away in a straight line. But it needs 3 + 3 = 6 moves and you need 5, so you escape.
- **Measuring from the ghost to you.** With `ghosts = [[-1, 0]]` and `target = [3, 0]`, the ghost starts right behind you. It needs 4 moves to the target and you need 3, so it never catches up.

### Cost

Each ghost takes two subtractions, one sum and one comparison. For `n` ghosts that is O(n) time. We keep only your count and the current ghost's, so it is O(1) space.
