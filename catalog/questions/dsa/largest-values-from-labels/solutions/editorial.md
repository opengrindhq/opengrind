## Look for the best allowed item each time

Without the label rule we would take the largest values and stop. The label rule breaks that plan: a large value may have a label that has already given all it can.

So build the set one item at a time. Look at every item still allowed and pick the largest value. When its label reaches `use_limit`, rule out the other items with that label. Stop when `num_wanted` items are picked, or when nothing is allowed.

The picture below runs this with room for four items, two for each label. Watch how many items are shaded: each one is a look.

<figure data-figure="pick-best"></figure>

The total is right, but the same items are looked at again in every round. There are up to `num_wanted` rounds, each over up to `n` items. That is O(num_wanted × n) time. Picking all of 20,000 items takes about 200 million looks. The list of allowed items and the counts take O(n) space.

## Take the largest values first, within the label caps

An item that wasn't the largest in one round is compared again in the next. But the values never change, so their order never changes. Sort the items by value once, and the next best is always the next one along.

One walk is then enough. Keep a count for each label in a hash map, which finds the count for a label in constant time on average. At each item:

- If the set already has `num_wanted` items, stop.
- If the item's label has given fewer than `use_limit`, pick the item and add one to that count.
- Otherwise skip it. Its label is full, and no later step makes room.

In the picture below, each label has its own row. Watch the row of label 0: once it has given 9 and 8, the 7 and the 5 are crossed out as the walk reaches them. The smaller 6 and 3 are picked instead.

<figure data-figure="value-order"></figure>

### Why taking the largest is safe

Say the walk reaches an item whose label has room, and take any valid set that agrees with our picks so far but leaves this item out. If the item fits, adding it loses nothing. If it doesn't fit, the set holds a later item in its way: one with the same label if that label is full, or any later one if only the set is full. That later item is no larger, so swapping the two never lowers the total.

So every pick keeps a best set within reach. Taking the best allowed choice at each step, and never undoing it, is called a greedy method.

### The trap

It is tempting to keep the `num_wanted` largest values first and check the labels afterwards. On values `[9, 8, 1]` with labels `[0, 0, 1]`, two wanted and one for each label, that keeps 9 and 8. Then it drops the 8 and returns 9. The answer is 10, because the 1 should take the free place. Check the label during the walk, so a skipped item never uses up a place.

### Cost

Sorting takes O(n log n) time. The walk looks at each item at most once, so sorting is the larger part. The sorted copy and the counts take O(n) space.
