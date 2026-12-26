## Measure one gap only

A list has far more pairs than values, and any pair could hold the largest difference. We will call the difference between two values their gap.

The plain way is to measure the gap of every pair and keep the largest. The picture below does that on the first example.

<figure data-figure="every-pair"></figure>

Five values already need ten gaps. For 5,000 values it is about 12.5 million, and doubling the list makes about four times as many. Nearly all of that work is thrown away.

So look for a reason to skip a pair. Place the values by size on a line. Now a gap is a distance, and the order in the list doesn't matter. In the next picture, watch what happens to a pair when there is a dot outside it.

<figure data-figure="widen"></figure>

The largest gap always joins the smallest value and the largest value. So find those two values, subtract once, and forget every other pair.

### Odd or even

A number is odd when splitting it into twos leaves one over. That is the remainder after dividing by 2. This property, odd or even, is called parity. The picture below splits the largest gap of each example.

<figure data-figure="split-in-twos"></figure>

### Why it never misses

Every value lies between the smallest and the largest. So both ends of any other pair lie there too, and its gap can't be larger. Several pairs may share the largest gap, when values repeat. They all give the same number, so the answer is the same.

### Two ideas that measure too little

**From the first value only.** This is one short pass, but it assumes the first value is at one end of the largest gap. The test `first-element-trap` has it in between.

<figure data-figure="from-first"></figure>

**Neighbours only.** This assumes the largest gap joins two values that are next to each other in the list. The test `adjacent-trap` keeps them apart.

<figure data-figure="neighbours-only"></figure>

### One slip in the code

Don't start the smallest value at 0. No value in the list is below 0, so it would stay there. On the third example, `[7]`, the gap would come out as 7 - 0 = 7, and the answer as ODD. Start from the first value of the list instead.

### Cost

Finding the two values takes one pass, or one pass for each. Either way the time grows in step with the list: O(n). For 5,000 values that is about 10,000 comparisons instead of 12.5 million gaps. Only two values are kept, whatever the length, so the extra space is O(1).
