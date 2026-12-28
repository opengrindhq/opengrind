## Count, then take the largest count each type can still use

Every type would like to pack all its items. But two types can't pack the same number, so some must leave items out. Which ones?

The slow way is to try every choice: each type packs 0, 1, 2 and so on, up to all its items. With 10 types of 10 items each, that is 11 choices for each type, or about 26 billion plans. We need to build the best plan directly.

The order of the items doesn't matter, only how many there are of each type. So count them, and picture each type as a pile of squares.

### One number to remember

Take any plan and read its packs from largest to smallest. Each one is smaller than the one before. So we could build the plan in that order, and remember a single number: the cap, the most the next type may pack. After a pack of 4, the cap is 3.

That only works if the large packs really do come first. The picture below takes the types in the order they first appear in `items = [7, 5, 2, 5, 2, 5, 9, 2, 5, 2]`. Type 7 has one item. Watch what its pack does to the last column, which shows the numbers no later type can use.

<figure data-figure="small-first"></figure>

### Largest count first

So sort the counts from largest to smallest. Each type packs the smaller of two numbers: its own count and the cap. Then the cap moves to one below that pack. When the cap reaches 0, stop.

The picture below runs this on the same items. Crossed squares are items left out. Watch the third type: it can't reach the cap, so the number 2 goes unused.

<figure data-figure="take-down"></figure>

This is a greedy method: each type takes the most it can, and we never go back to change a pack.

### Why it's correct

Compare our packs with any other plan's, both from largest to smallest. The other plan's first pack can't be above the largest count, and ours equals it.

Now look at a later pack, say the third. In the other plan, three types pack at least that many, so it can't be above the third largest count. It must also be below that plan's second pack, which is no larger than ours. Our third pack is the largest number that meets both limits. The same holds all the way down, so no plan packs more in total.

### Two traps

The cap must go one below the last pack. If it stays at the pack itself, equal counts slip through. The picture below shows this on `items = [4, 4, 7, 7]`.

<figure data-figure="same-number"></figure>

The other trap is running past zero. On `items = [8, 3, 9, 1, 6]` every type has one item. The first packs 1, and the cap is 0. Code that keeps going packs 0, then -1, -2 and -3, and returns -5. The answer is 1.

### Cost

Counting reads the `n` items once. There can be as many types as items, so sorting the counts takes O(n log n) time. The walk over the counts is one step for each type. The counts take O(n) space.
