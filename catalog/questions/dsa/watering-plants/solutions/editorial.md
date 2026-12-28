## Track the water and refill when short

The plants are watered in a fixed order, so there is no route to choose. The hard part is counting. A trip back to the river makes you walk the same stretch of road again, and it is easy to count a step twice or miss one.

We could move one step at a time and count each one. That is correct. But with 1,000 plants and a refill before almost every one, it is about a million small moves. We can count a whole trip at once instead.

Say you have just watered plant 1, and the can is too low for plant 2. The picture below compares the two ways to get there: straight on, or by way of the river.

<figure data-figure="detour"></figure>

Both ways end with the same green step onto plant 2. The refill only adds the orange steps: 2 back to the river, and 2 out to where you were.

This works for any plant. Plant `i - 1` stands `i` steps from the river. So a refill before plant `i` adds `i` steps back and `i` steps out, which is `2 * i`.

That splits the count into two parts:

1. **The green steps.** Each plant is reached by one step from the place before it. There are `n` of them, so start the total at `n`.
2. **The orange steps.** Add `2 * i` each time the can has less than plant `i` needs, and fill the can.

After either case, take the plant's water out of the can. Following the rules one plant at a time like this is called simulation.

The picture below runs this on the fourth example, where the can holds 6. First compare the top two bars: is there enough water? Then watch the row for that plant.

<figure data-figure="walk"></figure>

The two refills add 4 and 8. With the 5 green steps, the answer is 17.

### Why the count is right

The rules decide every trip. You go back when the can is short of the next plant's need, and at no other time. After a refill the can always has enough, because no plant needs more than `capacity`.

Every step of the walk is then either green or orange, and never both. The green step onto plant `i` happens once, with or without a refill. That is why a refill adds `2 * i` and not `2 * i + 1`.

### When the can holds exactly enough

A can with exactly the right amount waters the plant with no trip. So the test is `water < plants[i]`, not `water <= plants[i]`. The picture below runs the wrong test on `plants = [2, 3]` with `capacity = 5`.

<figure data-figure="tie"></figure>

The wrong test can also return too little. On the third example it refills early, near the river, and returns 9 instead of 11. The rules don't allow that trip.

### Cost

Each plant takes one comparison and a few sums, so the time is O(n). We store only the water left and the total, so the space is O(1).
