## Check every pair of slots

Two people can share many free stretches, and most may be too short. So first, what does a single pair of slots share?

Take `[12, 20]` and `[15, 22]`. Both people are free from the later start, 15. That lasts until the earlier end, 20. So they share 5 minutes, and a meeting of 4 fits. It starts at 15, the later start.

If the earlier end comes before the later start, the pair shares nothing.

The simplest solution measures every pair and keeps the earliest meeting that fits. The picture below runs it on the fourth example. Each step takes one slot of the first person and fills one row of the grid.

<figure data-figure="every-pair"></figure>

Watch the green stretch. The first fit is `[24, 28]`, but a later row finds `[15, 19]`. The slots come in any order, so we can't stop at the first fit.

This is correct, because no pair is skipped. But 10,000 slots each make 100 million pairs. That is O(n × m) time and O(1) space, which is too slow.

## Sorted two pointers

Sort each list by start, and compare the first slot of each person. In the picture below they are `[0, 4]` and `[2, 10]`. They share only 2 minutes, which is too short.

Now look at which one ends first: `[0, 4]`. Could it fit the meeting with another slot? The second person's later slots start at 10 or after, because one person's slots never overlap. By then `[0, 4]` is over. **When the shared part is too short, the slot that ends first is finished.**

So drop it and step to that person's next slot. Keep the other slot, since it may still meet that next one. Then measure again, and stop at the first fit.

Watch the grid in the picture. Each step measures one pair, and dropping a slot crosses out every pair it had left.

<figure data-figure="walk"></figure>

Checking every pair filled all sixteen cells. Here five measurements find the answer. Moving one index through each sorted list like this is called two pointers.

### Why the first fit is the earliest

A pair is skipped only when one of its slots is dropped. That slot is over by the time the other one starts, so the pair shares nothing.

The pairs still ahead use the current slots or later ones. Their later start can't come before the current one. So the first fit starts earliest, and the walk can stop there.

When both slots end together, both are finished, and dropping either one is safe.

### Two traps

**Walking the lists unsorted.** On the fourth example, that walk drops `[11, 13]`, then meets `[24, 29]` with `[23, 30]`. It returns `[24, 28]`, but the answer is `[15, 19]`.

**Testing with `>` instead of `>=`.** With `slots1 = [[0, 5]]`, `slots2 = [[0, 5]]` and `duration = 5`, the shared part is exactly long enough. The strict test returns an empty list.

### Cost

Sorting takes O(n log n + m log m) time. Each step of the walk then finishes one slot, so there are fewer than `n + m` steps. The sorting sets the total. The sorted copies take up to O(n + m) space, and the walk itself keeps only a few numbers.
