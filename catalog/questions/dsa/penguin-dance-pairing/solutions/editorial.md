## Split by wish and match in sorted order

Each pair has to please two penguins at once, and one good pairing can use up a partner someone else needed. Trying every way to pair them up is hopeless: even 10 males and 10 females allow over 3 million ways.

### Which pairs can work at all

Start with the wishes and forget the heights. Suppose he wants someone taller and she does too. Then each must be taller than the other, which is impossible. Two who both want someone shorter fail the same way.

So **every pair joins one who wants taller with one who wants shorter**. That leaves two separate line-ups:

- males who want someone taller, with females who want someone shorter;
- females who want someone taller, with males who want someone shorter.

The picture below places the penguins of example 4 one at a time. Watch the grid: each male crosses out the females who share his wish. That removes 12 of the 25 pairs.

<figure data-figure="split"></figure>

Nobody is in both line-ups, so a pair made in one never costs the other anything. Solve each alone and add the two counts.

### Who gets whom inside a line-up

Now both wishes come down to one test: the one who wants taller must be strictly shorter than the other. Which partner to choose still matters. If the male of height 3 takes the female of height 9, the males of heights 7 and 8 have nobody. The female of height 6 would have done for him.

So sort both sides from shortest to tallest. Take those who want someone shorter in that order. Compare each with one penguin only: the shortest still waiting on the other side.

- **The waiting one is shorter.** Pair them.
- **The waiting one is as tall or taller.** So is everyone else waiting. This penguin suits nobody, so skip it. The same one keeps waiting.

The picture below runs both line-ups. In the grid, crossed cells are pairs that never needed a look. Of the 13 pairs left by the wishes, only 5 are compared.

<figure data-figure="walk"></figure>

Taking the best choice at each moment, and never undoing it, is a **greedy** algorithm. Moving one position along each sorted list is called **two pointers**.

### Why no pair is lost

A penguin is skipped only when everyone waiting is too tall for it. It might suit someone already paired, but swapping it in would add no pair.

When the walk pairs A with a taller B, some best plan may differ: A dances with Y, and X dances with B. Swap them, so A dances with B and X with Y. That works, because X is shorter than B, and Y comes after B in the sorted order, so Y is at least as tall. The count is the same. If only one of A and B had a partner, that partner gives way, and the count is still the same.

### The traps

- **Letting equal heights pair.** Both wishes are strict. With `males = [4]` and `females = [-4]`, the answer is 0. Comparing with `<=` gives 1.
- **Moving both positions after a refusal.** Only the refused penguin is finished. With males 1 to 4 who want taller and females 1 to 4 who want shorter, the answer is 3. Moving both gives 0.
- **Swapping the sides in the second line-up.** There the females want taller, so they go first in the call.

### Cost

Splitting takes O(n). Sorting the four groups takes O(n log n), and each walk looks at every penguin at most once. So the total is O(n log n) time. The four groups hold every penguin once, which is O(n) space.
