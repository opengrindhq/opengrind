## Count each letter, then compare the counts

The string gives us letters in any order, but the question is about their counts. So we need every count before we can say `true`.

The simplest way takes one different letter at a time and reads the whole string to count it. Then it compares the counts. With 26 different letters, that is 26 readings of the string. Each reading skips over every letter but one.

We can count all the letters in a single reading if each letter keeps its own count. A hash map does that: it goes straight from a letter to its count, in one step on average. Read a letter, and add one to its count.

There are at most 26 letters, so both ways take time in proportion to the string. The map saves the repeated readings: one instead of up to 26.

The picture below counts the second example, `s = "xyxzzy"`. Watch each letter add a box to its own row and leave the others alone.

<figure data-figure="count-letters"></figure>

Now only the counts matter, and there is no need to compare every pair. If all the counts are the same, they all equal any one of them. So take the count of the first letter as the target, and compare each count with it.

The next picture carries on with the same string. Watch each row turn green when it is as long as the target.

<figure data-figure="check-equal"></figure>

### Why it's correct

If every count equals the target, all the counts equal each other, so `true` is right. If one count differs, that letter and the first letter have different counts. That alone makes the answer `false`, so the code can stop there.

It doesn't matter which letter gives the target. The C++ and Java code use an array of 26 counts, so their target comes from the first letter in the alphabet that appears. The answer is the same.

### Where it goes wrong

It's tempting to check only the length. Equal counts mean the length divides evenly by the number of different letters. But the reverse isn't true. The picture below shows it on `s = "aabccc"`.

<figure data-figure="check-uneven"></figure>

An array of 26 counts holds a 0 for each letter that isn't in the string. Skip those. Compare them too, and `"xyxzzy"` returns `false`, because `a` has count 0.

A string like `"aaaa"` has one different letter and one count. Nothing can differ from it, so the answer is `true`.

### Cost

Reading the string takes one step for each of its `n` letters. Comparing takes at most 26 more. That is O(n) time. There are never more than 26 counts to keep, however long the string is, so it is O(1) space.
