## Try every removal order

A bigger block scores much more: two boxes make 4, but four make 16. So we want boxes of one colour to touch before we remove them. The hard part is knowing what to clear first.

Taking the longest block first can go wrong. In `[7, 3, 7, 7]` that takes the pair at the end for 4, and the total is 6. Clear the 3 first and three 7s touch, for 1 + 9 = 10.

The simplest way that is always right is to try everything. Remove one block, score it, and what is left is the same question on a shorter row. Keep the best total over every first block.

The picture below does this for the three boxes of the fourth example, `[7, 3, 7]`. Watch the row where the 3 has gone: its two 7s touch.

<figure data-figure="every-order"></figure>

No order is skipped, so the answer is right. But `n` boxes can be removed in more than `n!` orders. Remembering each row doesn't save us. With `n` different colours, any of the `2ⁿ` sets of boxes can be the row that is left.

## Stretches with a carried count

Instead of asking which block goes first, look only at the front block: the first box and any of its colour touching it. It goes now, or it waits for a later box of its colour while everything between is cleared. The picture below shows both choices on the first example.

<figure data-figure="wait-or-go"></figure>

Both choices leave stretches: runs of neighbouring places in the original row. That is far fewer than all the sets of boxes. But the last stage shows a catch. The same stretch is worth more when boxes that waited are joined in front of it.

So each question has three numbers: where the stretch starts, where it ends, and how many boxes of its first colour are joined in front. Call that last one `carried`. The front block is then `carried + 1` boxes.

- **It goes now.** Score its length squared, then add the rest of the stretch with nothing in front.
- **It waits for the box at `mid`.** Add two answers: the boxes between, with nothing in front, and the stretch from `mid`, with the whole front block joined to it.

Try going now and every possible `mid`, and keep the most. Save each answer, so no question is solved twice.

The picture below runs this on the first example. Watch the last two boxes. Alone they make 4, but with two boxes joined in front they are part of a block of 16.

<figure data-figure="stretches"></figure>

Solving every stretch from shorter ones like this is called interval dynamic programming. The extra number is what makes this one hard.

### Why it is correct

In any order of rounds, the front block leaves alone or together with some later box of its colour. If it leaves with one, take the nearest as `mid`. Everything between has to be gone by then, and it can't join anything outside, because the front block and `mid` still stand on its two sides. So the two parts can be solved apart and added.

When the next box already touches the front one and has its colour, the code joins them at once. That is safe, because one block of 5 scores 25, while blocks of 2 and 3 score only 13.

Waiting is not always better. In `[1, 2, 1, 2, 2]`, joining the 1s gives 9 at most. Letting the first 1 go now lets all three 2s meet, for 11.

The usual slip is to save answers by start and end only. On `[2, 1, 2, 2]` that returns 6, because the last two boxes keep the 4 they made without a box in front.

### Cost

There are at most `n` starts, `n` ends and `n` counts, so O(n³) questions. Each tries at most `n` places for `mid`. That is O(n⁴) time and O(n³) space. With 100 boxes that sounds like 100 million steps, but far fewer happen: a stretch has to start after the boxes joined to it, and only boxes of one colour can join.
