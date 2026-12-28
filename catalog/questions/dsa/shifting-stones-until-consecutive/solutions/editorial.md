## Play the slow game, recount every stretch

There are far too many different games to play them all. The shortest and the longest each have their own trick, so take them one at a time.

### The most moves

A lifted stone must land between the stones that stay. So the outermost stones only ever move closer together, and any spot left outside them is lost.

That gives a careful player a plan. Lift an edge stone and put it on the nearest free spot, so the move uses up only one. Then lift the new edge stone on the same side, and go on until no spot is free.

The first lift is the only wasteful one. It gives up every free spot between that edge stone and its neighbour. We can choose which end to waste, so we play the game once from each end and keep the longer one.

Watch the crossed-out spots in the picture below. Lifting 8 first loses nothing, and the game takes 3 moves. Lifting 15 first loses 13 and 14, and the game takes 1.

<figure data-figure="slow-game"></figure>

No game can be longer. Every move fills a free spot, and the first one must also give up the gap at one end.

### The fewest moves

Now look at the end of the game. The `n` stones fill `n` spots in a row. Pick that stretch of spots first: stones already inside it can stay, and every stone outside must move in. So we want the stretch that already holds the most stones.

It is enough to try stretches that begin at a stone. If a stretch begins at an empty spot, slide it right to its first stone. It loses no stones.

<figure data-figure="every-stretch"></figure>

The best stretch, 8 to 12, has one empty spot. The stone at 15 lands there, and the game ends after 1 move.

### Cost

Say the outermost stones are `d` apart. The slow game can take about `d` moves. Each move scans the line and sorts the stones, so the games take O(d² log d) time. Recounting every stretch adds O(n²). The list of free spots takes O(d) space. Positions go up to 10⁹, so this is far too slow.

## Count the free spots, slide one window

Every move of the slow game uses up one free spot. So we don't have to play it: **the number of moves is the number of free spots left after the first lift.**

Sort the stones into `s`. If the left edge stone is lifted first, the others run from `s[1]` to `s[n-1]`. That is `s[n-1] - s[1] + 1` spots, and `n - 1` of them hold stones. The rest are free. In the example, 15 − 9 + 1 = 7 spots hold 4 stones, so 3 are free. Lifting from the right works the same way with `s[0]` and `s[n-2]`. Take the larger count.

### One pass for the fewest

The slow version recounts each stretch from nothing. But when the stretch starts at a later stone, it also ends later. Every stone that was inside, except those we passed, is still inside.

So keep two positions in the sorted list: the first stone inside and the last. Move the first along one stone at a time, and move the last forward while the next stone fits. This is called a sliding window. In the picture below, only a red stone or a stone that has just joined needs a check.

<figure data-figure="slide"></figure>

### The one case that costs two

Counting the stones outside goes wrong in one case: `n - 1` stones form a solid block, and one stone is far away. Take stones at 1, 2, 3, 4 and 10, the test `trap-block`. The count says one move, from 10 to 5. But 5 lies outside the stones that stay, so the rules forbid it.

<figure data-figure="lone-stray"></figure>

The answer is 2. Move 1 to 6, which is allowed because 10 is still further out. Then move 10 to 5.

No other case needs this. If the one empty spot is inside the block, the last stone lands there directly. If two or more stones are outside, first slide a stretch that runs past the last stone left until it ends there. It holds at least as many stones. Now at most one end of the stretch is empty, and some stone lies further out on that side. So one stone can land on that end while another is still further out, and the rest fill the spots in between.

### Cost

Sorting takes O(n log n) time. After that, both ends of the window only move forward, so the pass is O(n). The total is O(n log n) time, with O(n) space for the sorted copy.
