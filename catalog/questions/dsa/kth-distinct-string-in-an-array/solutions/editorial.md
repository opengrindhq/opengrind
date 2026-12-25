## Count each string by scanning

When you read a string, you can't tell yet whether it is distinct. Another copy may sit at the far end of the array.

The simplest way is to go and look. Take the strings in array order. For each one, read the whole array and count its copies. If there is just one, the string is distinct, so add 1 to `found`. When `found` reaches `k`, return that string. If the array ends first, return the empty string.

The picture below runs this on the first example, with `k = 2`. Purple marks every copy of the string being checked.

<figure data-figure="count-again"></figure>

It is correct, because each string is tested exactly as the question defines it, and in the right order. But every string reads the whole array again. With `n` strings that is O(n²) time and O(1) extra space. At the limit of 1,000 strings it is a million comparisons, which still runs in time.

Look at the two steps that check pear. Both found 2 copies, so the second read taught us nothing new.

## Count once, then scan in order

A string's count doesn't depend on where you stand. So count every string once, before judging any of them.

Keep the counts in a hash map, a table that finds the number stored for a string in about one step.

1. Go through `arr` once. For each string, add 1 to its count.
2. Go through `arr` again from the front. Each string with a count of 1 is distinct, so add 1 to `found`. Return the string that brings `found` to `k`.
3. If the second pass reaches the end, return the empty string.

The picture below runs both passes on the same example. Watch the blue counts in the first pass. Two of them turn orange when a second copy arrives, so choosing early would have been wrong.

<figure data-figure="count-then-walk"></figure>

The second pass never searches for a copy. One look at a count settles each string.

There may be fewer than `k` distinct strings. The picture below shows the second pass on the third example, where the array runs out first.

<figure data-figure="too-few"></figure>

### Why it is correct

After the first pass, a count of 1 means the string is here and nowhere else. The second pass meets the distinct strings in array order, because it reads the array itself. So the one that brings `found` to `k` is the `k`-th.

### The traps

- **Numbering the first copy of every string.** In `["a", "b", "a", "c", "c", "d"]` with `k = 2`, that gives `b`. But `a` repeats, so it gets no number. The distinct strings are `b` and `d`, and the answer is `d`.
- **Sorting the distinct strings.** In `["mango", "apple", "kiwi"]` with `k = 1`, the answer is mango. It comes first in the array, though apple comes first in the alphabet.
- **Reading the map in the second pass.** Some languages' maps give strings back in an order of their own. The array always has the right order.

### Cost

Each pass reads every string at most once, and one look at the map takes about constant time for strings this short. So the time is O(n). The map holds one count for each different string, up to `n` of them, so the space is O(n). Keeping one count for each kind of item is called frequency counting.
