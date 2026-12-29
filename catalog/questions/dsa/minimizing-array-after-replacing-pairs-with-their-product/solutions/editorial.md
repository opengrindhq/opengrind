## Try every last group

Every move changes the row, so the number of ways to play it out is huge. But each number left at the end is the product of some stretch of neighbours. Call that stretch a group. So we never follow the moves. We only choose where to cut the row into groups.

Which groups are allowed? A number alone always is, even above `k`, because it needs no move. A longer group is allowed when its product is at most `k`. With no zero inside, the products made along the way are never bigger than the final one, so every move is allowed too. A group with a zero can start merging at the zero, and every product is 0.

So every plan has some last group, and the numbers before it are a shorter version of the same question. Let `best[i]` be the shortest length the first `i` numbers can reach. Try every start `j` for the last group. If the group is allowed, that plan leaves `best[j] + 1` numbers. Keep the smallest.

The picture below fills these lengths for the first example. Each step checks one column of the grid under them: the groups that end at the newest number.

<figure data-figure="every-cut"></figure>

This is correct, because no last group is skipped. Filling a table from answers to shorter versions like this is called dynamic programming.

It is slow, though. A row of `n` numbers has about `n²/2` groups, so this takes O(n²) time. The table takes O(n) space. With 100,000 numbers there are about 5 billion groups.

Look at the green groups again. The last group used was always the longest one that fits.

## Grow each group as far as it can go

Leave zeros aside for now, so every number is at least 1.

Take any allowed plan. Slide its first cut to the right, one number at a time, until the next number would take the product past `k`. The first group still fits. The second group only loses numbers, so its product can't grow, and it still fits too. If it loses all its numbers, the plan has one group fewer. Then do the same with the next cut.

The picture below does this to a plan that cuts early. Watch the number of groups.

<figure data-figure="slide"></figure>

**Sliding a cut to the right never adds a group.** So any best plan can be turned into the one where each group is as long as it can be. That is the only plan we need to build.

One walk builds it. Multiply the current group's product by the next number. If the result is at most `k`, the number joins. If not, the group ends, and that number starts the next one. Taking the best step at each point and never going back is called a greedy method.

The picture below runs this on the first example, over the same grid. Watch how each step settles groups without multiplying them out.

<figure data-figure="walk"></figure>

### A zero changes everything

The walk gives up on a longer group because a product never shrinks. A zero breaks that. The picture below runs the walk with no rule for zero on `nums = [9, 9, 0]` with `k = 5`.

<figure data-figure="zero"></figure>

The zero can take in the 9 beside it, since 9 × 0 = 0. The result is another zero, so it takes in the next 9 as well. A zero anywhere swallows the whole row this way. So the code looks for a zero first, and returns 1 if it finds one.

### Two details

The new group's product starts at the number that didn't fit, not at 1. Starting at 1 forgets that number. On the first example it lets the 5 join the 4 and the 1, and returns 2 instead of 3.

The product tried before a cut can reach a billion times 10,000. That doesn't fit in a 32-bit integer, so C++ and Java use a 64-bit one.

### Cost

The search for a zero and the walk each read a number once, so the time is O(n). We only store the product, the count and a position or two, so the space is O(1).
