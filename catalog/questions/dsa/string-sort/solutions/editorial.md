## One slot for each letter

The answer holds the same letters as `s`. The hard part is finding where each one goes without comparing it with all the others.

The simplest way is to build the answer from the front. Look through the letters that are left, take the smallest, and repeat. Each letter of the answer costs one look at everything left. For 100,000 letters that is about 5 billion looks, which is far too slow.

A built-in sort does much better. It takes about 17 comparisons for each letter, and that is fast enough here. But those comparisons work out which letter comes first, and we already know that.

Only 26 different letters can appear, and the alphabet fixes their order. So the one thing `s` has to tell us is how many of each letter it holds.

Give every letter a slot, from a to z, with a count that starts at 0. Then read `s` once. The slot number is the letter's code minus the code of `a`, so a is 0 and z is 25. In the picture below, the slots never move. Only the counts under them change.

<figure data-figure="count"></figure>

Now walk the slots from a to z and write each letter as many times as its count. Watch what happens at l, which appears twice.

<figure data-figure="write"></figure>

Sorting this way, by counts and not by comparing, is called counting sort.

### Why it is correct

The walk goes through the alphabet in order, so a letter can never be written after a later one. Each letter is written exactly as many times as it was read. So nothing is lost, nothing is added, and the answer has the same length as `s`. A count of 0 writes nothing.

The walk must reach the last slot. Suppose the second walk stops one slot early. The picture below runs that code on `zaz`.

<figure data-figure="drop-z"></figure>

Any string without a z still comes out right, so this mistake is easy to miss. Two others are easier to spot:

- Writing each letter once and ignoring its count. On `banana` that gives `abn`, but the answer is `aaabnn`.
- Using the letter's code as the slot without subtracting the code of `a`. Even `a` has code 97, far past the last slot.

### Cost

Say `s` has `n` letters. The first walk reads each one once. The second visits 26 slots and writes `n` letters. So the time is O(n), against O(n log n) for a built-in sort.

Apart from the answer, we keep only 26 counts, however long `s` is. So the extra space is O(1).
