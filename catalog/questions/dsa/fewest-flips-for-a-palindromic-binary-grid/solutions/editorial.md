## Try both values for every group

The mirror rules alone are easy. The count of 1s is what makes this hard, because it depends on the whole grid at once.

Start with the mirrors. A cell must equal its mirror in its row, and also its mirror in its column. So some cells are tied together, and each tied group ends up all 0s or all 1s. Step through the picture, which finds the groups of the fourth example.

<figure data-figure="groups"></figure>

Most groups hold four cells. A middle column or row gives groups of two, because those cells are their own mirror one way. The centre cell, when there is one, stands alone.

Making a group all 0s flips its 1s. Making it all 1s flips its 0s. So we can try both values for every group, and keep the cheapest grid whose 1s come to a multiple of 4.

The next picture does this for the first example, which has two groups. Watch the two green boxes at the end.

<figure data-figure="tries"></figure>

Nothing is missed, since every grid that obeys the mirror rules is tried. But each group doubles the number of grids, so `g` groups take O(2^g) time. A grid of 400 by 500 has 50,000 groups, so this never finishes. Finding the groups reads every cell, and storing them takes O(m · n) space.

## Group the mirrored cells and track the count modulo 4

The green boxes hold 0 and 4 ones, and both need the same flips from there on. That is no accident. Only the remainder after dividing by 4 decides which later choices work. Of all the ways to reach one remainder, only the cheapest can be part of the best answer.

So keep four totals, one for each remainder 0, 1, 2 and 3. Go through the groups once. From each total there are two moves:

- Make the group all 0s. Pay its 1s, and the remainder stays.
- Make the group all 1s. Pay its 0s, and the remainder grows by the group's size, modulo 4.

Keep the cheapest way into each box. Carrying the best result for each state like this is called dynamic programming.

The picture runs this on the fourth example. A blue arrow makes the group all 0s, and an orange arrow makes it all 1s. Only the cheapest way into each box is drawn.

<figure data-figure="remainders"></figure>

A group of four never changes the remainder. Only pairs and the centre do.

### Why it is correct

Every cell is in exactly one group, and the groups' costs add up. After each group, a box holds the cheapest way to reach its remainder, because both moves from every box were compared. At the end, remainder 0 is exactly the third rule.

Taking the cheaper value for every group is tempting, and it ignores that rule. On the fourth example it pays only 2, but keeps the centre at 1, so the number of 1s is odd. On the grid `[[1]]` it pays 0 and leaves one 1. The right answer there is 1.

Count each cell once. In a middle row or column, a cell is its own mirror. Adding it twice makes every group look like four cells, so the count rule seems to hold by itself. On `[[1, 0, 1]]` that gives 0, and the answer is 2.

### Cost

Each cell is read once, and each group does at most eight small comparisons. That is O(m · n) time. Only the four totals and one group are kept, so it is O(1) space.
