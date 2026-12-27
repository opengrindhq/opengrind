## Split at the halfway index

A circle has no end. If you follow the links, you never reach a node that says "stop here". So how do you know where the first half is over?

You count. With 6 nodes, each new list gets 3. The first 3 nodes from the head go to one list, and the other 3 to the other.

Then ask what has to change. In the picture below, the first half is blue and the second half is orange. Watch for the links that go from one colour to the other.

<figure data-figure="two-links"></figure>

There are only two, however long the circle is. One leaves the first half, and one leaves the second half. Turn each of them back to the head of its own half, and there are two circles.

The code does this on the list of values. It works out `half`, then goes round once with a counter `i`. While `i` is less than `half`, the value goes to `first`. After that, it goes to `second`.

The picture below runs it. Watch the two moments when a list becomes full. That is when its last link turns back.

<figure data-figure="halve"></figure>

The code never writes those two green arrows. In this question a circle is given as a plain list, and the step from the last value back to the first is understood. So `[30, 12, 45]` already means a circle of three nodes.

### Why it's correct

The counter runs from 0, so exactly `half` positions are less than `half`. The number of nodes is even, so exactly `half` are left for the second list. Each value is added at the end of its list, so the order stays the same.

The test must be `i < half`, not `i <= half`. With `<=`, the first list takes one node too many. On `[10, 20]` that gives `[10, 20]` and an empty list, but the answer is `[10]` and `[20]`.

The value itself never decides anything. A 0 is a node like any other, so don't filter out values that count as false. On `[0, 0, 0, 0]` such a filter returns two empty lists.

### Cost

Each node is visited once, so this is O(n) time. The two new lists hold all `n` values between them, so it is O(n) space.

### With real linked nodes

In an interview you may get only the head node, with no list and no count. You could go round once to count, then walk to the last node of the first half.

One lap is enough if you use two walkers. Both start at the head. `slow` moves one node at a time and `fast` moves two. Stop when `fast` is one node before the last, that is, when `fast.next.next` is the head. It has gone twice as far as `slow`, so `slow` is on the last node of the first half. This is the slow and fast pointer technique.

Now change the two links from the picture. Save `slow.next` first, because it is the head of the second list. Once `slow` leads back to the head, nothing else tells you where the second list starts. Then link the last node, `fast.next`, to the saved node, and `slow` to the head.

That version moves no values and makes no new nodes, so it needs only O(1) extra space.
