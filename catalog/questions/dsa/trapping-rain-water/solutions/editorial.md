## Scan both ways from every column

The hard part is that water doesn't care about its neighbours. A small column can sit deep under a pool whose walls are far away.

So forget the pools and ask about one column. Water over it can only stand as high as something holds it on both sides. The tallest column on the left holds that side, and the tallest on the right holds the other. Water rises to the lower of the two, and any more spills over there.

If we count the column itself on both sides, the level is never below its own top. Then the water over column `i` is `level - height[i]`, and it is never negative.

The picture below walks the fourth example. Watch column 3: it is 2 tall, and it ends up under the water.

<figure data-figure="each-column"></figure>

Each column looks along the whole row. That is O(n²) time and O(1) space. For 20,000 columns it is 400 million looks, mostly at the same columns again.

## Tallest-so-far arrays from both ends

Neighbouring columns ask almost the same question. The tallest up to column `i` is either the tallest up to column `i - 1`, or column `i` itself. So one pass can fill a box for every column.

<figure data-figure="left-pass"></figure>

The shading at the right end shows why one side is not enough. On `height = [3, 0, 1]`, a pass from the left alone counts 5 units, but the row holds 1. So make a second pass from the right, and take the lower box each time.

<figure data-figure="lower-box"></figure>

Three passes make O(n) time. The two rows of boxes take O(n) space. The method is known as prefix and suffix maximums.

## Fill layer by layer with a stack

We can also count the water sideways, in layers. A column waits until a taller one arrives on its right. Then it is the floor of a pool, and both walls are known.

Keep the waiting columns on a stack. Their heights never rise from bottom to top, so the next one down is the wall on the left. The picture below takes off one floor at a time. Watch the pool between columns 1 and 5: its last layer lies over three columns at once.

<figure data-figure="layers"></figure>

If the next one down is as tall as the floor, the layer is 0 deep and adds nothing. The layer over that next column covers both.

Each column joins the stack once and leaves at most once, so this is O(n) time. A falling row keeps every column waiting, so it is O(n) space. This is a monotonic stack.

## Two pointers moving inward

The two arrays keep both maximums for every column. But the level only needs the lower one.

Put a pointer at each end and compare the two columns under them. Say the left one is shorter. The right column is then at least as tall as anything seen from the left. So the left side is the lower side, and its level is the tallest seen from the left. The columns in between can't change that.

So settle that column and move its pointer inward. The picture below greys out the columns not looked at yet. Watch how each step finishes its sum without them.

<figure data-figure="walk-in"></figure>

### Why the other side is always tall enough

A pointer only leaves a column when the other pointer's column is at least as tall. So the tallest column seen so far is always under one of the pointers. When the left column is shorter, that tallest one is on the right, and it holds the water in. When the two are equal, either side is safe to settle.

Moving the taller side breaks this. On `height = [3, 0, 1]` it would leave the 3 first, while the right side has only shown a 1.

### Cost

Each step settles one column, so there are `n - 1` steps and O(n) time. Two pointers, two maximums and a total take O(1) space.
