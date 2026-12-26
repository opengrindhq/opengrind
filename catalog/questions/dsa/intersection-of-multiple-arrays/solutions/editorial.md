## One pass over the lists, then one over the values

A value belongs in the answer only if every list holds it. One list without it is enough to rule it out. So how do we check all the lists without searching each one again and again?

The simplest way takes each value of the first list and searches every other list for it. A value found in all of them is kept, and the kept values are sorted at the end.

That is correct, but it reads the same lists many times. Say the first list has 500 values and the others hold 500 more. In the worst case that is 500 searches of 500 values, or 250,000 comparisons.

Those searches keep asking the same question: is this value in that list? We can turn it around. Read each list once, and let each of its values record that one more list holds it.

So we keep a count for each value. A list never repeats a value, so it adds at most one to any count. At the end, a value's count is the number of lists that hold it. The values we want are the ones whose count equals the number of lists.

The picture below runs this on the first example, one list per step. Watch 5. It misses the second list, and the third list can't bring it back.

<figure data-figure="keep-up"></figure>

This is frequency counting: storing how many times each value was met. Here the counts sit in an array, with the value as the index. Values go up to 1000 and index 0 is never used, so the array needs 1001 slots.

The last pass goes through the values from 1 to 1000 and keeps those with a full count. That order is ascending, so the answer needs no sort.

### Why it is correct

If a value is in every list, each list adds one, so its count equals the number of lists. If some list lacks it, that list adds nothing. The other lists add at most one each, so the count stays too low. Nothing is missed, and nothing extra gets in.

With a single list, a full count is 1. Every value in the list is returned, in ascending order.

### Why two lists are not enough

It is tempting to keep any value that two lists hold. With exactly two lists that works. The picture below shows it going wrong on three.

<figure data-figure="two-is-not-all"></figure>

The same rule returns nothing for a single list, where no count can reach 2.

Another shortcut compares the first two lists and stops. Take `[1, 2, 3, 4]`, `[2, 3, 4, 5]` and `[1, 3, 5]`. The first two share 2, 3 and 4, but the third list has only the 3. The answer is `[3]`.

### Cost

Let `S` be the total length of the lists. We read each number once, then look at 1000 counts. That is O(S) time, plus a fixed 1000 steps. For the lists of 500 and 500 above, it is about 2,000 steps instead of 250,000.

The array has 1001 slots however long the lists are, so the extra space is O(1). The answer itself is not counted.
