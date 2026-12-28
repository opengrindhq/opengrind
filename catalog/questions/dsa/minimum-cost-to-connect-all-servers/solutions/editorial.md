## Sort, then add the neighbour gaps

Any two servers can be linked, so there are far too many plans to try them all. The hard part is knowing that a cheap plan is the cheapest.

Start with the first plan that comes to mind: link each server to the next one in the list. Put the servers on a number line, and a link becomes a bar between two dots. It costs as much as it is long. The picture below adds the links one by one. Watch for the stretches that two bars share.

<figure data-figure="given-order"></figure>

This plan costs 14. It goes back and forth, so it pays for some stretches twice. How little could any plan pay?

Take one gap between two neighbours on the line. It has servers on both sides and none inside. The picture below shows every link that could cross it.

<figure data-figure="one-stretch"></figure>

**Every gap must be crossed by some link, so every gap must be paid for at least once.** Linking just the neighbours pays for each gap exactly once.

So sort the values and add up the differences between neighbours. The picture below does this. Watch the bars fill the line without overlapping.

<figure data-figure="pay-once"></figure>

### Why it's correct

Any plan that joins all the servers must cover the whole line from the smallest server to the largest. So no plan can cost less than all the gaps added together. The neighbour links cost exactly that, and they join every server. Two equal servers have a gap of 0, so their link is free.

The cheapest set of links that joins everything is called a minimum spanning tree. In general it takes more work to find. Here the servers lie on a line, so sorting them gives it to us.

### Cost

Sorting takes O(n log n) time, and adding the gaps takes one more pass. The sorted copy takes O(n) space.

## Largest value minus smallest

Look at the last step above again. The bars lie end to end, from the smallest server to the largest. Together they are as long as the whole stretch:

`(4 − 1) + (6 − 4) + (9 − 6) = 9 − 1`

Each server in the middle is added once and subtracted once, so it cancels out. **Only the smallest and the largest values are left.** We don't need the order in between, so we don't need to sort.

One pass over the list finds both values. The picture below reads the first example in the order given. Watch what happens when 6 arrives, after 1 and 9.

<figure data-figure="two-ends"></figure>

### Why it's correct

A server inside the stretch splits one gap into two. The two parts add up to the old gap, so the total stays the same. Only a server outside the stretch makes it longer, and then it becomes the new smallest or largest.

Start both values at the first server, not at 0. On `servers = [4, 1, 9, 6]`, a smallest value that starts at 0 never changes. The code then returns 9 when the answer is 8.

### Cost

We read each server once, so this is O(n) time. We keep two numbers, so it is O(1) space.
