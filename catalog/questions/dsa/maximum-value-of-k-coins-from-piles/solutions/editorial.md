## Try every count from every pile

A small coin can sit on top of a big one. So the best coin you can see is not always the best one to take.

In the last example the tops are 3, 6 and 2, and we take two coins. Taking the largest top each time gives 6 + 3 = 9. Taking the 2 first frees the 8 under it, and 2 + 8 = 10.

What can we choose, then? A pile only gives coins from its top down. Taking `t` coins from a pile always means its top `t` coins. So the only choice at each pile is how many.

The simplest way is to try every count. Go through the piles in order. At each one, take 0, 1, 2 or more coins, then solve the piles after it with the coins left. Keep the best total.

Step through the picture. Each level of the tree is one pile, and each line is a count taken from it. Watch for the orange boxes.

<figure data-figure="every-count"></figure>

This is correct, because every mix of counts is tried. The orange boxes show why it is slow. Taking one coin from the first pile, or one from the second, leaves the same question: one coin left at the third pile. It is solved from scratch both times.

With `n` piles of up to `m` coins there can be `(m + 1)^n` mixes, so time is O((m + 1)^n). The recursion goes one level deep for each pile, so space is O(n).

## Combine the piles one at a time

For the piles still to come, it doesn't matter which coins we took. Only how many we took, and what they are worth.

So for each number of coins, keep just the best total. Let `best[j]` be the most value from taking at most `j` coins from the piles seen so far. Before any pile, every box is 0.

To add a pile, first work out running totals of its coins: `prefix[t]` is the worth of its top `t`. Then fill a new row. For box `j`, take `t` coins from this pile and the other `j - t` from the piles before. The total is `prev[j - t] + prefix[t]`, where `prev` is the row before this pile. Taking none here just copies the old box.

Step through the picture. The top row is `prev`, the middle row is `prefix` and the bottom row is `best`. Blue is taken from the piles before, orange from this pile, and the sum adds the two. The box turns purple when that total wins, and grey when the old value stays.

<figure data-figure="pile-by-pile"></figure>

In the last row, box 2 already holds 9, from 3 and 6. Taking only the 2 makes 8 and loses. Taking the 2 and the 8 makes 10 and wins.

Choosing one option from each group under a limit is called a grouped knapsack. Here each pile is a group, and its options are the counts.

### Why nothing is missed

The best choice takes some count `t` from the last pile, and we try every `t`. Its other coins must be the best `j - t` from the piles before, or we could swap in better ones. That is the box we read.

"At most `j`" is safe too. Every coin is worth at least 1 and there are at least `k` coins. So the best total for at most `k` coins always uses all `k`.

Read from the old row, never from the row being filled. Otherwise a pile can be used twice. On the single pile `[4, 9, 2]` with `k = 3`, that mistake returns 17, but all three coins are worth only 15.

### Cost

Each box tries every coin count of the pile once. Over all the piles that is `S` counts for each of `k` boxes, where `S` is the total number of coins. So time is O(S × k), at most 4 million steps here. Two rows and the running totals hold at most `k + 1` numbers each, so space is O(k).
