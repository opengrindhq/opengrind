## Keep a list of copies and search it

Picking a random copy wants one plain list. Taking a value out wants to know where in that list it sits. Doing both quickly is the hard part.

Start with the list alone. Give every copy its own place, so a value held twice is there twice. Then `get_random` draws one position, and each copy has the same chance.

The other two methods have to search. `insert` reads the list to see whether the value is there, then adds the copy at the end. `remove` reads until it finds a copy, takes it out, and moves everything after it one place back.

The picture below steps through the fourth example, one call at a time. Watch the brace: it marks the copies each call read.

<figure data-figure="scan"></figure>

It is correct, but `insert` and `remove` can read every copy. That is O(n) time per call for n copies, and O(n) space. With tens of thousands of copies and 200,000 calls, it is billions of steps. The `scan-killer` test is built to be too slow for it.

## A list of copies, and for each value the positions of its copies

The list wastes time in two places. It searches for a copy, and it shifts everything after the one it removes. Each has its own fix.

To find a copy, keep a hash map, a table that finds a value's entry in one step on average. A value can have several copies, so its entry is a set of positions, one for each copy. To remove a value, take any position from its set.

Closing the gap needs no shifting, because the order of the list means nothing. Move the last copy into the gap and drop the end of the list. This is often called swap and pop.

One copy has now moved, so one set is out of date. In the moved value's set, the old last position becomes the gap's position. If the copy taken out was already the last one, there is no gap and nothing moves.

The picture below runs this on the fourth example. When a copy leaves the middle, an arrow brings the last copy into its place. Watch `remove(5)`: the 3 moves to position 0, and its set changes with it. The next call, `remove(3)`, depends on that change.

<figure data-figure="fill-gap"></figure>

### Why it is correct

After every call, two things hold. The list holds each copy once, with no gaps. And each value's set names exactly the positions where that value sits. `insert` adds one position to both. `remove` changes at most two positions, and updates both to match.

So a value has a set exactly when it has a copy, which is what `insert` and `remove` report. And a fair draw over positions is a fair draw over copies.

Three slips break this:

- Keeping a plain set of values, so one remove takes out every copy. The `twice-then-remove` test catches it.
- Drawing from the distinct values, so a value with three copies is no more likely than a value with one. The `skewed-draws` test catches it.
- Leaving the moved value's set as it was. The `moved-copy-removed-next` test removes a value right after it moved.

The value moved may be the value being removed, when both the gap and the end hold it. The same steps work: its set loses both positions, then gains the gap's position back.

### Cost

Each call does a few hash lookups and changes a fixed number of places in the list and the sets. That is O(1) time per call on average. Every copy takes one place in the list and one in a set, so the space is O(n) for n copies.
