## Check bulky and heavy separately

Each rule is one comparison. What's easy to get wrong is how the rules join: a box can be bulky in two ways, and four labels come out of two yes-or-no answers.

The direct way writes four long conditions, one for each label. Each must repeat the bulky rule and the heavy rule. It takes a fixed number of steps, so it isn't slow. But the same limits are typed again and again, and one slip gives one label a different rule from the others.

People also shorten the bulky rule to its volume part. The picture below tries that on the second example, a long, thin box. Watch the label that should have stayed.

<figure data-figure="volume-only"></figure>

The sides were never checked, so a box with a side of 12000 was called `Neither`. The test `side-exactly-10000` catches this too.

The labels depend on only two facts: is the box bulky, and is it heavy? So answer each question once, keep the two answers, and choose the label from them. This saves no time over four conditions. It saves writing each rule more than once.

For bulky, we need the longest side and the volume. If the longest side is short of 10000, so are the other two, so one check against 10000 covers all three. The picture below walks the third example. Watch the labels get crossed out, first a row and then a column.

<figure data-figure="two-answers"></figure>

### Why one label is always left

Every box is either bulky or not, so exactly one row stays. Every box is either heavy or not, so exactly one column stays. A row and a column meet in one cell, and that cell's label has both answers right.

The code returns at the first label that fits, so it asks for `Both` first. If it asked "is it bulky?" first, a box that is also heavy would leave with `Bulky`.

### Exactly at a limit

All three rules say "or more", so a number equal to its limit counts. Use `>=`. With `mass > 100`, a small box of mass 100 gets `Neither` where `Heavy` is right. The test `mass-exactly-100` catches this. The tests also try 99 and 9999, one below the limits, which don't count.

### The volume needs 64 bits

Three sides of 100000 make a volume of 10^15. A signed 32-bit integer, the usual `int` in C++ and Java, stops at about 2.1 billion. The next picture keeps the volume in 32 bits, for a box of 2000 by 2000 by 1000.

<figure data-figure="wrapped"></figure>

The test `volume-wraps-in-32-bits` is this box. In C++ and Java, make the first side a 64-bit integer before multiplying. Converting the finished product is too late, since it has already wrapped. Python integers grow as needed, and a JavaScript number holds 10^15 exactly.

### Cost

There are two multiplications and a few comparisons, whatever the size of the box. That is O(1) time. The code keeps a fixed number of values, so it is O(1) space.
