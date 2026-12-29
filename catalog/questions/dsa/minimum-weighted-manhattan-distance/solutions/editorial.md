## Try every crossing

Every point pulls the spot towards itself, and a heavy point pulls harder. The pull runs in two directions at once, across and down, so it's hard to see where it balances.

Once we pick a spot, the cost is plain arithmetic. Each point pays its weight times its distance. So we could try spots and keep the cheapest.

Which spots? Only those with an x some point has and a y some point has. Slide the spot between two neighbouring x values, and every step changes the cost by the same amount. The cost can't dip in the middle of the gap, so one end is at least as cheap. The same holds for y.

The picture below runs this on the first example. Each cost is split into the part paid along x and the part paid along y. Watch how those two parts repeat.

<figure data-figure="every-crossing"></figure>

This is correct but slow. With n points there can be n² crossings, and each one adds up n payments. That is O(n³) time, far too much for 100,000 points. The sorted values take O(n) space.

The small tables show the way out. The x part depends only on x, and the y part only on y. So we can find the best x and the best y one at a time, as two easier questions on a line.

## Weighted median on each axis

Take x alone, and stand at one of the given values. Move one step right. Every point at or behind you gets one step further away, so together they add their weights. Every point ahead gets one step nearer, so together they save theirs.

So compare the two sums. While the weight ahead is larger, moving right makes the cost smaller. No sum changes between two given values, so we can jump from each to the next.

The picture below does this for x on the fourth example, then for y. Blue is the weight at or behind you, and orange is the weight ahead.

<figure data-figure="weigh"></figure>

We stop at the first value where blue is at least as large as orange. There, the running sum of weights has reached half of the total. This value is called the **weighted median**: the middle of the list, if each value were written once for every unit of its weight.

The spot takes one coordinate from each axis. One more pass adds up what every point pays to reach it.

<figure data-figure="pay"></figure>

### Why it's correct

Every value we passed had more weight ahead than behind, so moving on was cheaper. After the stop, going further only moves weight from orange to blue. No later step can lower the cost again. And since the two parts never affect each other, the best x and the best y together give the best spot.

Three shortcuts fail:

- **The middle by count** ignores the weights. With x values 0, 1, 2 and weights 1, 1, 100, it stands at 1 and pays 101. Standing at 2 costs 3.
- **The best given point** misses crossings. On the fourth example the cheapest of the four points costs 31, but the spot (3, 2) costs 30.
- **Half the total, rounded down,** stops too early. The fourth example weighs 9 in all, and the first y value already holds 4. Stopping there costs 32. Comparing the two sums avoids the division.

### Cost

Sorting each axis takes O(n log n) time, and the passes after it are linear. The two sorted lists take O(n) space. The answer can reach 200,000,000,000, so C++ and Java need 64-bit sums.
