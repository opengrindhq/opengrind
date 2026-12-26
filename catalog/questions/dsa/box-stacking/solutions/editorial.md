## Three items per box, one best stack each

A box has no fixed height here. Turn it, and its base and its height both change, so you can't even say how tall a box is until you know which way it lies.

So list the ways. Sort a box's three sides. Each side takes a turn as the height, and the other two make the base. Call each of these an **item**: a base and a height. The names `height`, `width` and `length` in the input no longer matter.

The picture below makes the items for the first example.

<figure data-figure="three-ways"></figure>

Now a stack is a list of items, each with a base strictly smaller on both sides than the one below. The same item can't appear twice, because its base is not smaller than itself. So the "as many as you like" in the question asks nothing more of us.

### The plain way

Try every set of items and keep the tallest one that stacks. Each item is in or out, so `n` box types give 2^(3n) sets. Even 10 types give about a billion.

### Ask what is on top

Most of that work is repeated. Say a 1 × 2 base goes on top of a 2 × 3 base. All that matters about the stack below is its height, so we only want the tallest one with 2 × 3 on top. We can work that out once and reuse it.

So for each item, find `best`: the tallest stack with that item on top. Look at the items that can hold it, take the largest `best` among them, and add this item's height. If nothing can hold it, it stands on the ground.

An item that can hold another has a larger short side. Sort the items by short side, largest first, and every `best` we need is ready when we need it.

Watch the last step of the picture below: six items can hold 1 × 2, and only the tallest of their stacks matters.

<figure data-figure="tallest-ending"></figure>

Remembering `best` for each item and building on it is dynamic programming.

### Why it is right

Every stack has some item on top. Take that item off, and what is left has a top item that can hold it. We tried every item that can, and used the tallest stack for each. So no stack beats its top item's `best`, and the answer is the largest `best`.

It need not be the last one. In the third example the last `best` is 1, and the answer is 9.

### The traps

**Laying each box on its largest base.** It leaves the most room above, but it also gives each box its smallest height. The picture below runs it on the first example.

<figure data-figure="flat-only"></figure>

**Never turning a box.** One box with sides 3, 1 and 2 gives 3 if it stays as it came. Lay one copy on its 2 × 3 base and stand another on top, on its 1 × 2 base. That gives 1 + 3 = 4.

**Letting equal sides stack.** A cube would then hold its own copies. For the single 7 × 7 × 7 cube, the code would add its three equal items and return 21, not 7.

### The cost

There are 3n items, and each one looks at every item before it. With 200 box types that is about 180,000 checks, so the time is O(n²). Sorting is cheaper, at O(n log n). The items and their `best` values take O(n) space.
