## Check every pair of ranges

One range can share a part with several ranges of the other list, or with none. So the first question is what a single pair shares.

Take `[1, 4]` and `[2, 7]`. A number in both must be at or after both starts, so it is at least the later start, 2. It must be at or before both ends, so it is at most the earlier end, 4. They share `[2, 4]`.

The rule is the same for any pair. The shared part runs from the later start to the earlier end. If the later start is past the earlier end, they share nothing.

The simplest solution applies this rule to every pair. The picture below runs it on the fourth example. Each step takes one range of the first list and fills one row of the grid. Sixteen cells give only five green bars.

<figure data-figure="every-pair"></figure>

This is correct, because no pair is skipped. The shared parts also come out from left to right, since both lists are in order.

With `n` ranges in one list and `m` in the other, it takes O(n × m) time. At 1,000 ranges each, that is a million pairs, which still fits the limit. But most of those pairs are far apart, and we never needed to look at them. The output takes up to O(n + m) space.

## Walk both lists with one index each

Compare the first range of each list. In the picture below they are `[0, 3]` and `[1, 6]`, and they share `[1, 3]`. Now look at which one ends first: `[0, 3]`.

Could `[0, 3]` meet anything else? The next range of the second list starts after `[1, 6]` ends, so after 6. By then `[0, 3]` is long over. **The range that ends first is finished, because every later range of the other list starts after both.**

So drop it and step to the next range in its list. Keep the other range, since it may still reach that next one. Then compare again.

Watch the grid in the picture. Each step compares one pair, and dropping a range crosses out every pair it had left.

<figure data-figure="walk"></figure>

Checking every pair filled all sixteen cells. Here six comparisons are enough, and the other ten are ruled out. Moving one index through each list like this is called two pointers.

### Why nothing is missed

A pair is skipped only when one of its ranges is dropped. That range had already ended before the other one starts, so the pair shares nothing. When both ranges end at the same number, both are finished, and dropping either one is safe. When one list runs out, the ranges left in the other have nothing to meet.

### Two traps

**Always moving the first list.** A long range can meet several others. With `[0, 10]` against `[1, 2]`, `[3, 4]` and `[5, 6]`, dropping `[0, 10]` after one comparison finds only `[1, 2]`. It ends last, so it must stay.

**Testing with `<` instead of `<=`.** `[1, 5]` and `[5, 9]` both hold 5. The later start equals the earlier end, and the shared part is `[5, 5]`. A strict comparison loses it.

### Cost

Each step moves one index forward by one, and neither goes back. So there are fewer than `n + m` steps, each with constant work: O(n + m) time. Each step adds at most one shared part, so the output takes up to O(n + m) space. Beyond the output, only the two indices are kept.
