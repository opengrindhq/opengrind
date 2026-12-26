## Search the whole list on every pop

Adding a value is easy. The hard part is that each pop needs the largest value waiting now, and the waiting values keep changing.

The simplest way is a plain list. A push puts its value at the end. A pop reads the whole list, reports the largest value and removes it. If the list is empty, it reports `-1`.

The picture below runs the first example. Watch the bracket: it covers every value a pop has to read.

<figure data-figure="scan"></figure>

This is correct, but every search starts again from nothing. A pop costs O(n) time, so n operations can cost O(n²). With 50,000 pushes and then 50,000 pops, that is about 1.25 billion values read. The list takes O(n) space.

## Keep the largest value on top

A pop asks for one value, the largest. It never asks how the others are ordered. So we keep just enough order to have the largest value in a known place.

Put the values in a tree with one rule: no value is larger than its parent, the value above it. Follow the parents up from any value and they never get smaller. So the top holds the largest. This is a **max-heap**.

- **Push:** add the value at the end. While its parent is smaller, swap the two. The value climbs.
- **Pop:** report the top, or `-1` if the heap is empty. Move the last value to the top. While a child is larger, swap it with the larger child. The value sinks.

The picture below runs the same example. Watch the top: it holds the largest value after every step.

<figure data-figure="heap-ops"></figure>

The tree needs no links. It fills level by level, so an array can hold it. The children of position `i` are at `2i + 1` and `2i + 2`, and its parent is at `(i - 1) / 2`, rounded down.

The next picture slows down two pops. Watch blue change from the left child to the right one.

<figure data-figure="sink"></figure>

### Why it's correct

Only the value we placed can break the rule. A climbing value is larger than its old parent, so also than everything under that parent. A sinking value lets its larger child move up, and the other child is no larger than that. So when the value stops, the rule holds everywhere, and the top is the largest again.

### What breaks it

**Looking at the left child only.** On the test `right-child-trap`, this puts 3 above 9, and the next pop reports 3.

<figure data-figure="left-only"></figure>

**Reporting the newest value.** That is a stack. On `lifo-trap`, 9 and then 4 are pushed. The pop must report 9, not 4.

**Treating 0 as empty.** 0 is a value like any other. Check how many values are left, not what the top holds. The test `zeros-and-empty-pops` catches this.

### Cost

A change follows one path between the top and the bottom. The picture below shows the longest path a push and a pop can take among 15 positions.

<figure data-figure="one-path"></figure>

Twice as many values add only one level. A heap of 50,000 values has 16 levels, so a value moves at most 15 times. Each push or pop costs O(log n) time, and n operations cost O(n log n). The heap takes O(n) space.
