## Walk right, then walk left

The target may appear many times, and you can set off in two directions. The nearest copy could be either way, even past the end of the list.

The simplest plan is to act it out. Walk right from the start, counting moves, until a word equals the target. Then go back to the start and walk left. The answer is the smaller count.

Going right, the first copy we meet is the nearest one that way. So the walk can stop there. The same holds going left.

The circle needs some care. Left of position 0 is the last position, and right of the last position is 0. The code gets this from the remainder: `(start_index + step * moves + n) % n`. Adding `n` keeps the number from going below zero.

The picture below runs both walks on the fourth example. Watch the walk left: it goes from position 0 to position 7 in one move.

<figure data-figure="both-walks"></figure>

Each walk makes at most `n - 1` moves, because by then it has seen every position. If neither finds the target, the answer is -1.

That is O(n) time and O(1) space. It can read the list twice, once each way, and the wrapping is easy to get wrong. We can do without the walks.

## Measure each copy both ways round

If we know where a copy sits, we already know how far it is. No walk is needed to count the moves.

Say a copy is at position `i`. Moving straight along the list takes `gap = abs(i - start_index)` moves. The circle has `n` moves all the way round, and the straight way uses `gap` of them. So the other way uses the rest, `n - gap`.

The copy's distance is the smaller of the two. Go through the list once, measure every copy like this, and keep the smallest distance.

The picture below does this on the same example. At each copy there is one blue cell for each move straight along the list. The cells left over, in purple, are as many as the moves the other way. Watch the last copy: its straight way is the longest of all, yet it is the nearest.

<figure data-figure="measure"></figure>

### Why it's correct

There are only two ways to reach a copy without turning back, and turning back only adds moves. We measure both ways for every copy. So the smallest number we keep is the fewest moves to any copy.

The usual mistake is to stop at the straight gap. On `words = ["x", "x", "x", "x", "t"]` with the start at 0, that gives 4. The answer is 1, because the last word is one move to the left.

If the start already holds the target, its gap is 0 and the answer is 0. If no word equals the target, the best is never set and stays -1.

### Cost

The list is read once, with a subtraction or two at each copy, so this is O(n) time. Comparing two words takes at most 100 letters, which we count as constant. Only a few numbers are kept, so it is O(1) space.

The big O is the same as for the two walks. What we gain is one plain pass over the list, with no wrapping to get wrong.
