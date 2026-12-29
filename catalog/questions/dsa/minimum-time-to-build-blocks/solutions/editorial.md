## Merge the two smallest

Splitting makes more workers, but every block built after a split has to wait for it. So which blocks should wait for the most splits?

### Look at a plan in time

A block is done after all the splits before it, plus its own time. The project ends when the last block is done.

The picture below shows two plans for `blocks = [3, 12, 1, 5, 2]` with `split = 4`. The first splits the work evenly. The second gives the longest block a worker after one split.

<figure data-figure="two-plans"></figure>

Both plans use four splits. What changed is who splits next, and so how long each block waits. The total fell from 20 to 17. Trying every plan would find the best one, but the number of plans explodes as blocks are added. We need a rule for which blocks wait.

### A pair acts like one block

Work back from the end. Two blocks always sit right after the deepest split, the one with the most splits before it. The picture below shows such a pair.

<figure data-figure="pair-as-one"></figure>

So once we know which two blocks belong together, we can replace them with one block of `split + the slower`. That leaves the same question with one block fewer.

### Which two to pair

The picture below takes a plan and looks at the two blocks that wait for the most splits. It trades them for the two quickest blocks.

<figure data-figure="trade"></figure>

The trade works on any plan. The quick blocks move to places where slower blocks stood, so they end no later than those did. The slower blocks move to places with no more splits than before, so they end no later either. So some best plan has the two quickest blocks as a pair at the bottom.

### Build the plan from the bottom up

Pair the two quickest blocks, put the pair back as one block, and repeat. Each round needs the two smallest values, then adds a new one. A **min-heap**, also called a priority queue, does this cheaply. It promises only that the smallest value is in front.

In the picture below, watch the third step. Both of the pieces it pairs were made by earlier steps.

<figure data-figure="join-quickest"></figure>

The finished tree is the second plan from the first picture, read from the top down. Joining the two smallest again and again is the idea behind Huffman coding. There a join costs the sum. Here it costs the larger one plus `split`.

### Where it goes wrong

- **Adding the split to the quicker half.** `max(a + split, b)` lets the slower half start before the split is over. On blocks 4 and 9 with `split = 3` it gives 9, but the answer is 12.
- **Sorting once and joining left to right.** The joined piece must go back in its place. On eight blocks of 1 with `split = 1`, one growing piece gives 8, but the answer is 4.
- **Splitting evenly.** On nine blocks of 1 and one of 100, with `split = 2`, the long block would wait for at least three splits and end at 106 or later. The answer is 102.
- **Splitting with one block left.** A single block needs no split, so the answer is its own time.

### Cost

Each round leaves one piece fewer, so there are `n - 1` rounds. Each takes two pieces out of the heap and puts one back, at O(log n) each. That is O(n log n) time.

The heap holds at most `n` values, so it takes O(n) space.
