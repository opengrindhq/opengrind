## Remember every node

A walk round a loop never ends, so you can't wait for the end. You have to notice that you are going round. Values don't tell you: two different nodes can hold the same value.

What does tell you is reaching the same node twice. So keep every node you pass in a set, a collection that answers "is this one in here?" in about constant time. At each node, ask the set. If the node is already there, the walk has come back, and the list loops. If the walk reaches an empty link, the list ends.

The picture below walks the first example. Its grey arrow is the last node's link, back to the node holding 8. Watch the set grow by one node a step, until the walk arrives at 8 a second time.

<figure data-figure="remember"></figure>

### The trap: remembering values

The boxes show values, so it is tempting to keep values in the set. The picture below does that on the hidden test `repeat-values`, a straight list holding 2, 7, 2, 7, 2. It has no loop. But the third node holds 2, the set already has a 2, and the walk answers true.

<figure data-figure="value-trap"></figure>

A node is the box, not the number in it. So the set holds the nodes themselves, and asks whether this very node is in it. A set of node objects does that in Python, Java and JavaScript; in C++ the set holds pointers to nodes.

### Cost

Each node is visited once, and each check of the set takes about constant time, so this is O(n) time for n nodes. But the set keeps every node it passes: O(n) extra space. The question asks for a fixed amount.

## Fast and slow pointers

Do we need to remember the whole path? Think of two runners on a track. If the track is a loop, the faster one laps the slower one. If it has an end, the faster one gets there first.

So walk with two pointers from the head. `slow` follows one link a step, and `fast` follows two. If `fast` reaches an empty link, the list ends. If the two ever land on the same node, the list loops. This is known as fast and slow pointers, or the tortoise and the hare.

The picture below runs it on the first example. Watch the bracket marked gap. Once `fast` has gone round the loop, it is behind `slow`, and the gap shrinks by one link a step.

<figure data-figure="two-speeds"></figure>

### Why they must meet

Once both pointers are in the loop, `fast` is some number of links behind `slow`. Each step `fast` moves two and `slow` one, so the gap drops by exactly one. It can't skip from one to below zero: from one it goes to zero, and zero is the same node.

With no loop, `fast` stays ahead and reaches the end first. The picture below runs the same straight list that fooled the set of values. At the last step `slow` is on the third node and `fast` on the last. Both hold 2, but they are different nodes, so that is no meeting. The link of `fast` is empty, so the answer is false.

<figure data-figure="run-off"></figure>

The loop checks `fast` and `fast.next` before each move, so `fast` never follows an empty link. That also covers the empty list, where the head itself is empty.

### Cost

`slow` takes at most n steps to reach the loop. Then the gap is shorter than the loop, so `fast` catches up within one more lap, at most n steps. Each step is constant work, so this is O(n) time. Two pointers are all it keeps: O(1) extra space.
