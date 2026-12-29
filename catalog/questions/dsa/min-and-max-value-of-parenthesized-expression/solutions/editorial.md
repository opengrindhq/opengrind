## Keep the least and greatest of every stretch

Every way of placing parentheses gives a value, and there are too many ways to try. Four digits have five groupings. Sixteen digits have 9,694,845.

A rule would be faster. Multiplying first often gives the least value, and adding first the greatest. On the first example, that gives 14 and 20, which is right. But zeros break the rule. On `3*7+1*0*6`, multiplying first gives 21 and adding first gives 0. The greatest value is 126, from `3 * ((7 + (1 * 0)) * 6)`.

So we do need to cover every grouping. The way out is that groupings share their inner parts, and each part needs solving only once.

### Look at the operator that runs last

Whatever the grouping, one operator runs last. By then, everything on its left has become one number, and so has everything on its right. Each side is a **stretch**: a run of neighbouring digits with the operators between them. How one side is grouped doesn't affect the other.

What must we know about the two sides? The picture below says the first plus of `3+5*2+4` runs last. Watch what the values of its right side do to the whole.

<figure data-figure="last-plus"></figure>

No value here is below zero. So when one side grows, a sum or a product never gets smaller. The least result comes from the two least values, and the greatest from the two greatest. That is why two numbers for each stretch are enough.

### Fill two tables

A stretch is only a first digit and a last one, so sixteen digits have just 136 stretches. Both sides of an operator are shorter than the stretch around it. So work from short stretches to long, and the sides are always ready.

The picture below fills both tables for `3+5*2+4`. Each step tries one operator as the last one. When the whole expression is tried, watch which operator gives the least and which the greatest.

<figure data-figure="both-ends"></figure>

The code multiplies or adds all four pairs of extremes and keeps the smallest and largest. With these two operators, the pairs least-least and greatest-greatest would be enough. All four become necessary once a value can be negative.

Filling a table of stretches from short to long is called interval dynamic programming.

### Why nothing is missed

Every grouping has some last operator, and we try them all. For each one, both sides are shorter stretches whose least and greatest are already known. No mix of values in between can go lower or higher.

### The near miss

It is tempting to walk from left to right and always join the next digit to what we have. That tries only one operator as the last one. The picture below runs it on the same expression.

<figure data-figure="left-to-right"></figure>

On `3+2*4` it returns 20 twice. It never finds `3 + (2 * 4) = 11`.

### Cost

With `n` digits there are about `n²/2` stretches. Each tries fewer than `n` operators, with constant work for each. That is O(n³) time, only 680 tries for sixteen digits. The two tables take O(n²) space.

Sixteen nines multiplied together pass a million billion, so the values need 64-bit integers.
