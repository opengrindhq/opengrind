## Keep the smallest and largest of every stretch

Parentheses decide which operator runs first, and we can't tell which order is best. The usual rule, `*` before `+` and `-`, already fails on the first example: it gives 14, but the answer is 20.

We could try every grouping. Four digits have five groupings, but 15 digits have 2,674,440. Most of that work is repeated, because many groupings share the same inner parts.

### Look at the operator that runs last

Whatever the grouping, one operator runs last. By then, everything on its left has become one number, and so has everything on its right. Each side is a **stretch**: a run of neighbouring digits with the operators between them. How one side is grouped doesn't affect the other.

So try each operator as the last one. What do we need to know about its two sides? The largest value of each seems enough. The picture below tests that on the fourth example, `1-5*2-6`.

<figure data-figure="last-minus"></figure>

A minus wants the smallest value on its right. So keep two numbers for every stretch: the smallest value it can make and the largest.

### Which values to combine

The picture below shows which ends each operator needs. Watch the times row: a product can be largest when both sides are smallest.

<figure data-figure="which-ends"></figure>

### Fill two tables

A stretch is only a first digit and a last one, so 15 digits have just 120 stretches. Both sides of an operator are shorter than the stretch around it. So work from short stretches to long, and the sides are always ready.

The picture below fills both tables for `1-5*2-6`. Each step tries one operator as the last one. Watch the right side when the whole expression is tried: its smallest value, -20, makes the answer.

<figure data-figure="both-extremes"></figure>

Filling a table of stretches from short to long is called interval dynamic programming.

### Why it is correct

Every grouping has some last operator, and we try them all. For each one, the best result uses a smallest or largest value of each side, never one in between. Both are in the tables, because every shorter stretch was finished first.

### The wrong end of a minus

A near miss keeps both values but always takes away the largest one. The picture below shows where it goes wrong.

<figure data-figure="wrong-end"></figure>

The same mistake gives 8 on `1-2-3*4`, where the answer is 11.

### Cost

With `n` digits there are about `n²/2` stretches. Each tries fewer than `n` operators, with constant work for each. That is O(n³) time, only 560 tries for 15 digits. The two tables take O(n²) space.
