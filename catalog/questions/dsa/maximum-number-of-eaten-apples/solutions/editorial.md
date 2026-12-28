## Eat from the batch that rots soonest

On most days there are several good apples to pick from, and you can eat only one. The hard part is choosing, because an apple you skip today may be rotten tomorrow.

Call the apples that grow on one day a batch. They all rot on the same day, so it doesn't matter which apple of a batch you eat. The only choice is the batch.

### What a careless choice costs

One natural rule is to eat the freshest apples. The picture below tries it on the fourth example. Watch day 2, when it eats an apple that would have kept until day 5.

<figure data-figure="newest"></figure>

It eats 4 apples, but 5 are possible. On day 5 it has nothing to eat, because the one apple that could have waited is gone.

Eating the oldest apples first fails on the same example. On day 4 it eats the apple from day 2, and the whole batch from day 4 rots the next day. What matters is not when an apple grew, but when it rots.

### Why the soonest to rot goes first

Say two batches are good today. The picture below takes a plan that eats the later-rotting apple first, and swaps the two.

<figure data-figure="swap"></figure>

The swap never loses an apple. The one that rots later is good on every later day that the other one is. So some best plan eats from the batch that rots soonest today. The same argument then holds tomorrow. A choice that is safe at every step like this is called greedy.

Skipping a day never helps either. If something is good today, eating it now uses a day that would otherwise be lost.

### The walk, day by day

Each day has three jobs, in this order:

1. Add the batch that grows today, if there is one.
2. Throw away every batch that has rotted.
3. If a batch is left, eat one apple from the one that rots soonest.

Step through the picture below. In each day's column, compare the blue cells and look for the one whose row rots first.

<figure data-figure="walk"></figure>

Day 4 is the day to look at twice. The new batch goes in front of an older one, because it rots sooner. Then day 5 comes after the tree has stopped growing, and there is still an apple to eat. So the loop runs until the days are over and no batch is left.

### Finding the front batch quickly

Reading every batch every day is slow when there are thousands of them. A min-heap keeps the smallest item on top, and adds or removes an item in O(log n) time. We store each batch once, as its rot day and the apples left in it, ordered by rot day.

Storing batches matters. One entry for each apple could mean 400 million entries.

The heap also makes throwing away easy. If the top batch is still good, so is every batch under it. If it has rotted, remove it and look again, since the next one may have rotted too. On `falling-shelf`, all the batches rot on the same day. Removing only one a day there counts 8 apples instead of 5.

### Cost

Each batch is added once and thrown away at most once. The walk visits the `n` days of the input and at most `d` days after them, where `d` is the largest value in `days`. Eating on a day costs O(log n) at most. So the time is O((n + d) log n).

The heap holds at most one entry for each day of the input, which is O(n) space. The JavaScript version keeps the counts in a separate list with a place for each rot day, so that list grows with `d` too.
