## Replay from the start for each demand

The same demand can give different outputs. A demand of 5 is fine for a full bag of 8, but invalid when only 4 gifts are left. So what matters is the number of gifts in the bag when the demand arrives.

That number depends on every demand before it. The simplest way to get it is to replay them. For each demand, start with a full bag and apply every demand up to this one. The last one replayed gives the output.

The picture below does this for five demands, with a capacity of 8 and a threshold of 3. Each step is one replay. Watch how much of each row is orange.

<figure data-figure="replay"></figure>

Every replay follows the rules from a full bag, so every output is right. But five demands took 15 cells of work. For 100,000 demands it is about 5 billion. That is O(n²) time, which is too slow.

## One pass with a running count

Look at the orange cells again. They were replayed only to learn one thing: how many gifts are in the bag now. We already knew that when the row above ended.

So keep that number and never start over. The next demand doesn't care how the bag got to 4 gifts, only that it holds 4. Call the number `current`, and start it at `capacity`. For each demand:

1. If the demand is larger than `current`, output -1 and change nothing.
2. Otherwise subtract it. If what is left is below `threshold`, set `current` back to `capacity`.
3. Output `current`.

The picture below runs the same five demands. First compare the demand with the bag above it. Then compare what is left with the purple threshold below it.

<figure data-figure="one-number"></figure>

Following the rules one demand at a time like this is called simulation. The number that is updated as we go is a running count.

### Why it's correct

`current` is right before the first demand, because the bag starts full. Each demand then changes it exactly as the rules say. So it is right before the next demand too, and so on to the end.

### Two easy slips

**Refilling at the threshold.** The bag refills when fewer than `threshold` gifts are left. Exactly `threshold` is enough to stay as it is. The picture below runs a version that uses `<=` in place of `<`, on the second example. It refills early twice, and all three outputs come out wrong.

<figure data-figure="early-refill"></figure>

**Subtracting before checking.** An invalid demand must leave the bag as it was. Take a capacity of 5, a threshold of 2 and the demands 3, 3, 1. After the first demand, 2 gifts are left. If the second 3 is subtracted anyway, the count becomes -1. The last demand then looks invalid too, but its real output is 5. Check first, then subtract.

### Cost

Each demand takes one or two comparisons and at most one subtraction. For `n` demands that is O(n) time. Besides the list of outputs, we store only a few numbers, so the extra space is O(1).
