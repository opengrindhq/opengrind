## Search from each bomb

One bomb's circle shows only what goes off next. Those bombs have circles of their own, and the blast travels on through them. So we need the whole chain from a start, not only its first step.

Take one pair first. Bomb `i` sets off bomb `j` when the centre of `j` is inside the circle of `i`, or on its edge. With `dx` and `dy` as the gaps between the two centres, that is `dx² + dy² <= r²`, where `r` is the radius of `i`. Comparing squares avoids a square root, so nothing is rounded.

Only the radius of `i` appears in that test. So a blast can go one way and not come back. The picture below checks one pair in both directions, then draws an arrow for every yes.

<figure data-figure="links"></figure>

The arrows depend only on where the bombs are and how big their circles are. They are the same for every start. So the bombs one start sets off are exactly those you can get to by following arrows from it.

To find them, keep a line of bombs that have gone off but whose circles we haven't checked. Take the next one and count it. Look at every other bomb: if it is in the circle and hasn't gone off yet, mark it and put it in the line. When the line is empty, the count for that start is final.

Then do the same from the next bomb, with all the marks cleared. The answer is the largest count. The picture below runs this on the fourth example. Watch start 1: bomb 1 reaches only bomb 0 by itself, but the chain ends with four.

<figure data-figure="search"></figure>

If each arrow is a link in a directed graph, this is a breadth-first search from every bomb. The line is a queue. A stack would find the same bombs in another order, which is depth-first search.

### Why the count is right

A bomb joins the line only when a bomb that went off has it in its circle, so nothing is counted that shouldn't be. And every bomb that goes off has its whole circle checked, so none is missed.

The marks make each bomb count once. They also stop two bombs that reach each other from going back and forth for ever.

Clear the marks for each start. In `small-listed-first`, the first start sets off only the small bomb. If its mark stayed, the big bomb would skip it and count 1. The answer is 2.

### Why grouping bombs fails

It is tempting to join two bombs when either one reaches the other, and return the largest group. That forgets which way the blast goes. The picture below runs this on `undirected-trap`.

<figure data-figure="two-way"></figure>

The middle bomb is set off from both sides, but passes nothing on. The group has 3 bombs, and no start sets off more than 2.

### Cost

There are `n` starts. Each start checks at most `n` circles, and each circle is compared with `n` bombs. That is O(n³) time, or about a million checks for 100 bombs. The marks and the line hold at most `n` bombs, and each start makes them afresh, so the space is O(n).

The squared distance can be about 2 × 10¹⁰, too big for a 32-bit integer. The C++ and Java code use 64-bit integers for it.
