## Try every set of swaps

Swapping one index can change the terms on both sides of it. So we can't judge a swap on its own.

Call the difference inside one index its gap. Call the difference between a lower value and the next upper value a link. The score is all the gaps plus all the links.

The simplest way is to try everything. At each index, keep it, then swap it, and try both with every choice for the rest. Score each finished pair of arrays.

The picture below scores all eight sets of swaps for the fourth example. Watch the gaps: they never change, because a swap only turns `x - y` into `y - x`. Only the links change.

<figure data-figure="every-choice"></figure>

This is correct, because no set is skipped. But each extra index doubles the number of sets. For `n` indices that is O(n · 2^n) time, with O(n) space for the choices and the recursion. At 5,000 indices it never finishes.

## Best score for each choice

Look again at one row of scores in that picture. All four sets in it make the same choice at the last index. So they leave the same lower value there.

If the arrays went on, the next link would read only that lower value. All four would gain exactly the same from then on. The ones behind could never catch up, so only the row's best is worth keeping.

That leaves two numbers per index: the best score if this index is kept, and the best if it is swapped. To work out a new number:

- Take each of the two numbers for the index before, and add its link to this index.
- Keep the larger sum.
- Add this index's own gap.

Step through the picture. The purple value is the one on top at the new index. Below it is the blue value if the index before was kept, and the orange one if it was swapped. The bottom grid adds each link and crosses out the smaller sum.

<figure data-figure="two-totals"></figure>

Building each answer from the best answers for a shorter start is called dynamic programming. The final boxes hold 38 and 35, the best of each row in the first picture. Four steps replaced eight sets.

### Why both numbers are needed

At index 1, swapping leads with 22 against 20. Yet the answer 38 comes through the 20. Its next link is 10, and the leader's is only 3. A lead now can be lost at the next link, so we can't drop either choice.

That is what breaks the greedy rule. It leaves index 0 alone, then always takes the larger link. On `arr1 = [1, 9]` and `arr2 = [8, 3]` it scores 18, but swapping index 0 gives 21.

With a single index there are no links, so the answer is its gap.

### Cost

Each index works out two numbers, and each reads two numbers before it. That is O(n) time. Only the last two numbers are stored, so it is O(1) space.

The total can reach almost 10 billion, so use a 64-bit integer in languages with fixed sizes.
