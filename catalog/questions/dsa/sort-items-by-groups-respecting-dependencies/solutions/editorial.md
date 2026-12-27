## Order the items, then order the groups

There are two rules, and each one alone is easy. Together they pull against each other. An order that obeys every "comes before" rule may break a group apart. Keeping each group together may put an item too early.

The slow way is to try every line-up and check both rules. Seven items already have 5,040 line-ups, so this is hopeless for 30,000.

### First, only the items

Draw an arrow from each item to every item that must come after it. An item is free when no arrow is left pointing at it.

Take a free item, put it in the line-up, and cross off the arrows that leave it. That may free other items. Repeat until nothing is free. The picture below does this on the fourth example. Watch the blue items.

<figure data-figure="items-alone"></figure>

The picture shows the free items and the line-up as two rows. The code keeps them in one list. Everything before the point it has reached is placed, and everything after it is free and waiting.

Every arrow is obeyed, but group 0 is scattered. Pulling each group together where its first item stands gives `2, 1, 0, 4, 3, 5, 6`. Now 1 stands before 3, and the arrow from 3 to 1 is broken.

The item order can't tell us which group goes first. Something else has to.

### Arrows between blocks

Take the arrow from 3 to 1. Item 3 is in group 1 and item 1 is in group 0. A group can't be split, so all of group 1 must come before all of group 0. One arrow between two items orders two whole groups.

An item with no group can stand anywhere, so we make it a block of its own. The picture below takes each arrow between items and asks whether it leaves its block. If it does, the blocks get an arrow too.

<figure data-figure="lift"></figure>

The blocks and their arrows are the same kind of puzzle as the items. So the same steps put them in order: take a free block, cross off its arrows, repeat. An order built this way is called a topological sort.

### Put the two orders together

The block order says where each block goes. The item order says who goes first inside a block. The picture below lays the blocks down one at a time.

<figure data-figure="place"></figure>

In the code, reading the item order once and dropping each item into its block's list gives every list in the right order.

### Why it works

Every arrow is one of two kinds. If it stays inside a block, the item order puts its two ends the right way round, and pulling the block together keeps that. If it goes between blocks, the block order puts the whole first block before the whole second one.

Nothing valid is missed either. Any correct line-up is itself an order of the items. Read block by block, it is an order of the blocks. So if either order can't be built, there is no answer.

### When an order can't be built

If arrows run in a circle, nothing on the circle ever becomes free. The order comes back shorter than it should be, and we return an empty list.

The circle may be among the items, as in the second example. It may also be only among the blocks. In the picture below, the items can be lined up, but the blocks can't.

<figure data-figure="deadlock"></figure>

So check both orders.

Lone items need care here. In the fourth example, items 5 and 6 have no group. Treat them as one shared group, and it must come before group 0 because of item 5 and after it because of item 6. The code would return an empty list although an answer exists.

### Cost

Let `r` be the number of arrows between items. Each item, block and arrow is handled a fixed number of times. There are at most `n + m` blocks. That is O(n + m + r) time, and the lists of arrows take O(n + m + r) space.
