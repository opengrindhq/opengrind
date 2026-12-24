## Try every painting

The hard part is that a cheap color for one house can make the next house expensive. You can't see that from the first house alone.

The picture below shows it going wrong. Each house takes its cheapest color that the house before it didn't take. Watch what the first choice does to the two houses after it.

<figure data-figure="greedy"></figure>

So no color is safe to pick by its own cost. The simple fix is to try them all. Each house asks one question: given the color of the house before, what is the least cost from here to the end? For each color it may take, it adds that cost to the answer from the next house, and keeps the smallest sum.

Step through the picture on the third example. The last house gets the same question twice from two different houses above it.

<figure data-figure="every-painting"></figure>

Every allowed painting is one route down the tree, so none is missed. But each new house multiplies the paintings by `k - 1`. That is O(kⁿ) time in the worst case. The recursion goes one call deep per house, so it takes O(n) space.

## Compare every pair of colors

The tree repeats work because a house only cares about the color just before it. So a house has only `k` different questions, one per color. We can answer each one once, going along the row.

For each house, keep one total per color: the least cost of every house so far, if this house has that color. A new total is the house's cost plus the smallest total of the house before, among the other colors.

Step through the picture on the same example. The crossed-out total has the same color as the new one, so it can't be used, even when it is the smallest.

<figure data-figure="totals"></figure>

Why is it safe to keep only one total per color? Take the best painting that ends in some color, and remove its last house. What is left must be the cheapest painting ending in its own color. If a cheaper one existed, we could swap it in. This is dynamic programming: each answer is built from smaller answers that are already final.

Each of the `n` houses compares every color with every other, so this is O(n × k × k) time. Two rows of totals take O(k) space.

## Keep the two cheapest totals

Look at which total was the smallest for each new color. For almost every color it is the same one: the cheapest of the whole row. The only color that can't use it is its own.

That one color needs a backup, and the backup is the second cheapest total. So the next house needs just two totals, and the color of the cheapest one.

The picture below uses the fourth example, with four colors. A total is blue when it is the cheapest or adds the cheapest, and orange for the second. Watch two things. Each finished line is cut down to two totals. Then the next line is built from those two alone.

<figure data-figure="two-totals"></figure>

### Why two are enough

A house takes one color, so it can block at most one of the two totals. The other is still free, and no other total in the line beats it. If the two are equal, either one can be called the cheapest.

Three mistakes break it:

- **Adding the cheapest total to every color.** That lets two neighbors match. On `[[1, 5], [1, 5]]` it gives 2, but the answer is 6.
- **Losing the old cheapest.** If you find both totals in one scan, a new cheapest pushes the old one down to second place. Forget that, and the fourth example gives 14, not 11.
- **Skipping a tie.** The second cheapest may equal the cheapest. It only has to be in another color. Demand a larger value, and `[[1, 2, 3], [4, 5, 6], [7, 8, 9]]` gives 14, but the answer is 13.

### Cost

Each house scans its `k` colors a fixed number of times, so `n` houses take O(n × k) time. The code keeps one row of totals, which is O(k) space.
