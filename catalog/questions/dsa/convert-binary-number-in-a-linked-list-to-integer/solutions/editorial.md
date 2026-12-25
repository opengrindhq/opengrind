## Count first, then add up the places

In binary, the last bit is worth 1, the one before it 2, then 4, then 8. Each place is worth twice the place on its right. So what a bit is worth depends on how many bits come after it.

That is the difficulty here. We start at the head, and a linked list doesn't say how long it is. Standing on the first node, we can't tell whether its bit is worth 2 or 16.

The direct fix is to walk the list twice. The first walk counts the nodes. The second gives each bit its place: a bit with `after` nodes behind it is worth 2 to the power `after`. Add up what the ones are worth.

The picture below shows the second walk on the first example. Watch the place's worth halve at each step.

<figure data-figure="by-place"></figure>

This is correct, because it is what a binary number means. It takes O(n) time for n nodes and O(1) space. But it reads every node twice, and it must reach the end before it can add anything.

## Double and add each bit

We can avoid the count. Take the bits read so far as a complete number, as if the list ended here. The value of `1, 1` is 3.

Now one more bit arrives. It goes on the right, in the ones place. Every earlier bit moves one place left, so each is worth twice what it was. That means **the whole value doubles, and then we add the new bit**.

So keep one `value`, starting at 0. For each node, set `value = value * 2 + bit`. We never need to know what is still to come.

The picture below runs this on the same list. Each row is the value after one more bit, written in binary. Watch the head's 1 start in the ones place and end in the sixteens place.

<figure data-figure="build-up"></figure>

### Why it works

After each node, `value` is exactly the number spelled by the bits read so far. It is true at the start, where no bits give 0. Each step keeps it true, because the move left and the new bit are both counted. When the list ends, all the bits have been read, so `value` is the answer.

A bit is doubled once for every node after it. That is the same power of two the first approach worked out by counting.

### Where near misses go wrong

A 0 adds nothing itself, but it still moves the earlier bits. Stopping at the first 0 returns 1 on `1, 0, 1`, where the answer is 5.

The direction matters too. Making the head worth 1, the next node 2 and so on reads the number backwards. On `1, 0, 0` that returns 1, but the answer is 4.

### Cost

Each node is visited once, with one doubling and one addition, so the time is O(n). Only `value` and the current node are kept, so the space is O(1). With at most 30 bits, the value stays below 2 to the power 30 and fits a 32-bit integer.
