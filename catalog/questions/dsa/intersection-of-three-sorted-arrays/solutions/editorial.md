## Compare every triple

A value found in two lists is not enough. The third list has to hold it too, and we don't know where.

The simplest way takes one value from each list and asks whether the three are equal. Three values picked like this are a triple.

The picture below runs it on the first example. Each step tries one value of `arr1` with every pair from the other two lists.

<figure data-figure="every-triple"></figure>

It is correct, because no triple is skipped. No list repeats a value, so each shared value is found once. The answer follows the order of `arr1`, so it comes out sorted.

The cost is the three lengths multiplied: O(n1 × n2 × n3) time. With 1,000 values in each list, that is a billion triples, which is too slow. Beyond the answer it needs O(1) space.

Most of that work is hopeless. While trying 1, the code even compares it with 9, though `arr2` was already past 1 at its first value.

## Walk the three lists together

Keep one index in each list, and call the three values they point at the fronts. The first example starts with 1, 2 and 1.

Could 1 be shared? `arr2` is already at 2, and it only goes up, so it has no 1 left. **If the fronts are not all equal, the smallest one can't be shared, because a list with a larger front has already gone past it.** So drop it for good.

Each step then does one of two things:

1. **All three fronts are equal.** Keep the value, and move all three indexes.
2. **They are not.** Drop the smallest front from every list that has it at the front. The other lists wait.

Stop when any list runs out. Watch the crosses in the picture: each one is a value that no later step has to look at again.

<figure data-figure="walk"></figure>

Seven steps replace five full grids. Moving one index through each list like this is called three pointers.

### Why nothing is missed

A shared value is in all three lists. Whichever index reaches it first then waits, because any front not yet on it is smaller, and is dropped first. In time all three indexes stand on the value, and it is kept.

When one list runs out, nothing after that can be in all three. The values left in the other lists don't matter.

### Three traps

**Dropping the largest front.** The largest front may still be shared, since the other lists can climb to it. The picture below makes this mistake on the same lists.

<figure data-figure="wrong-drop"></figure>

The test `max-advance-trap` catches it too: with `[1, 2]`, `[2]` and `[2]`, it drops both 2s and returns an empty list.

**Moving all three indexes every time.** On the first example, this drops the 5 of `arr2` along with the 4 of `arr1`. It returns only `[3]`.

**Stopping at the first shared value.** In the test `two-common`, both 2 and 4 are shared, and returning early loses the 4.

### Cost

Every step moves at least one index, and no index goes back. So there are at most n1 + n2 + n3 steps, each with constant work: O(n1 + n2 + n3) time. Three lists of 1,000 values take at most 3,000 steps, not a billion triples. Beyond the answer, only the three indexes and a few values are kept, so it takes O(1) space.
