## Try every order of removals

A removal loses one value for good. It also decides which values can merge later, so we can't tell which removal is best.

The simplest way is to try them all. Take out each inner value in turn, merge its two neighbors, and ask the same question about the shorter array. Keep the largest result.

The picture below does this for the second example. Each line of the tree names the position taken out.

<figure data-figure="every-order"></figure>

It is correct, because no order is skipped. But 21 values already make 19 × 17 × 15 × … × 1 orders, which is over 650 million. Written n!!, that product hopelessly outgrows any time limit. The arrays waiting on the way down take O(n²) space.

## Make the merges from the front

Count positions from 0, and colour the even ones blue. Now take one value out. Its two neighbors have the same colour as each other, so their sum has one colour too. Every later value moves two positions left, which also keeps its colour.

So blue values only ever merge with blue values. The last value standing is at position 0, so it is a sum of blue values only. The others can never be part of it.

Which blue values can we choose? The first and the last can't be taken out, so they always count. Every blue value between them is ours to choose:

- **Zero or below:** take it out. Its two neighbors, which aren't blue, merge.
- **Above zero:** keep it. Take out position 1, and it merges into position 0.

The picture below makes these choices on the fourth example, always near the front. Watch the blue cells: no value ever changes colour.

<figure data-figure="merges"></figure>

Each step moves the rest of the array two positions left. That is O(n) work for each of about n/2 steps, so O(n²) time, and O(n) space for the copy.

## Keep the ends and the positive values at even positions

We never needed the merges. They only told us which values can count: the two ends, and any even position between them. So walk the even positions once. Add both ends whatever they are, and any value between them that is above zero.

The picture below adds up the same example.

<figure data-figure="adding"></figure>

### Why it's correct

No order can do better, because a value at an odd position never gets into the final value, and the two ends always do. And this total can be reached: the merges above reach it.

Two near-misses are worth running. Adding every even position, negative ones too, gives -1 on `drop-negative-middle`, where the answer is 2. Always removing the smallest inner value gives 3 on `typical-mixed`, where the answer is 13. Its first removal throws away the 4, which could have counted.

### Cost

One pass looks at every second value, so this is O(n) time. Only the total is stored, so it is O(1) space.
