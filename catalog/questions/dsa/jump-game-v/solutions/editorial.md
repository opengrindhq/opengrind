## Work from the lowest spot up

Call each index a spot. A walk can start on any spot and turn left or right at every stop. The heights in between can block it too. So it's hard to see where the longest walk begins.

The first idea is to try every walk from every spot. That is correct, but the number of walks explodes. In a row that only falls, with a large `d`, a walk from the top may visit or skip each lower spot. Every spot added to the row doubles the number of walks.

Most of that work is repeated. What a walk can do from a spot doesn't depend on how it got there. So each spot needs one number: the length of the longest walk that starts on it. The picture below shows what that number depends on.

<figure data-figure="one-spot"></figure>

The length for a spot is 1, for the spot itself, plus the largest length among the spots it can land on. If it can't land anywhere, the length is 1.

To use that rule, we need the lengths of the landing spots first. Every jump goes strictly down, so those spots are always lower. **Take the spots from lowest to highest, and every length you need is already known.**

The picture below runs this on the third example. Watch the crossed-out columns. They are the spots not worked out yet, and every one is too tall to land on.

<figure data-figure="lowest-first"></figure>

Saving the answer to each smaller question and building on it is called dynamic programming.

### Finding the landing spots

From spot `i`, look right one index at a time, for at most `d` steps. Each lower height is a legal landing. At the first height that is equal or taller, stop: it blocks everything behind it. Then do the same to the left. The picture below shows an equal height doing the blocking, on the second example.

<figure data-figure="same-height"></figure>

### Why it's correct

The scan finds every legal landing and no illegal one, because it stops exactly where the rule does. A walk is its first spot followed by a walk from one of the landings. So taking the largest known length covers every possible walk.

Spots of equal height can go in either order. Neither can jump to the other, so neither needs the other's length.

### The jump that isn't allowed

It's tempting to check only the distance and the height you land on. The picture below runs that idea on `arr = [1, 3, 2]` with `d = 2`.

<figure data-figure="jump-over"></figure>

Skipping the taller spot and carrying on makes the same mistake. The scan has to stop there.

### Cost

Sorting the `n` spots takes O(n log n). Each spot then looks at up to `d` spots on each side, which is O(n × d) in total. With 1,000 spots that is at most about a million looks. The time is O(n × d + n log n). The order, the lengths and the landings take O(n) space.
