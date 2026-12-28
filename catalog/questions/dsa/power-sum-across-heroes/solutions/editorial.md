## Every strongest and weakest hero

A list of `n` heroes has `2^n - 1` groups. With 100,000 heroes, we can't even list them. We need to add up powers without visiting each group.

A group's power depends only on its strongest and its weakest hero. The order of the list doesn't matter, so we can sort the strengths first.

Now fix a strongest and a weakest hero. Heroes outside those two in sorted order must stay out. Heroes between them can each be in or out, and the power stays the same. With `k` heroes between them, `2^k` groups share that power. A hero can also stand alone, with a power of its strength cubed.

The picture below does this for `[3, 1, 5, 2]`. The grid holds all 15 groups. Each step counts one block of them at once.

<figure data-figure="every-weakest"></figure>

Each group has one strongest and one weakest position in the sorted list, so it is counted once.

But 100,000 heroes make about 5 billion pairs. Each pair also works out a power of two, which takes a few steps for each binary digit of `k`. With `p` as the largest `k`, that is O(n² log p) time, and O(n) space for the sorted copy. It is too slow.

## Carry one sum from hero to hero

Look at one column of that grid. Every group in it has the same strongest hero, so the square is the same for all of them. We only need the column's weakest strengths, added up. The slow version works out that sum from the start for every hero.

Here is what saves the work. A new hero, at least as strong as everyone before it, can join any earlier group and never change its weakest.

So keep one sum: the weakest strength of every group so far, added up. In the picture below, watch it grow as each hero arrives.

<figure data-figure="joining"></figure>

The sum doubles, because each earlier group is there twice: without the new hero and with it. Then the hero alone adds its own strength. In code, that is `running = 2 * running + v`. This is called a running total.

The groups where the new hero is the strongest are the green ones and the orange one. Their weakest strengths add up to `running + v`, using the sum from before the hero arrived. Multiply by `v` squared, and the whole column is counted. The picture below adds up the four columns.

<figure data-figure="hero-walk"></figure>

The pairs needed ten steps on this grid. This needs four, one for each hero.

### Why it's correct

Every group has one last hero in sorted order, and that hero is its strongest. So the group is counted once, in that hero's column. Either the hero is alone, or the rest of the group is an earlier group, already in the sum.

Equal strengths need no special care. For `[5, 5]`, the second 5 joins the first without changing the weakest. The total is 125 + 125 + 125 = 375. Removing repeats first would return 125.

The order of the two updates matters. Use the sum for the hero's own column first, and only then double it. Doubling first returns 152 on `[3, 1, 2]`, but the answer is 76.

### Keeping the numbers small

The sums grow huge, so take the remainder modulo `10^9 + 7` as you go. A square can reach `10^18`, which just fits in 64 bits. Multiplying it again would not fit, so reduce the square first. In JavaScript, use BigInt, because plain numbers lose digits above about `9 × 10^15`.

### Cost

Sorting takes O(n log n) time. The walk is a single pass with constant work for each hero, so sorting decides the total. Beyond the sorted copy, we store only two sums, which is O(1) space.
