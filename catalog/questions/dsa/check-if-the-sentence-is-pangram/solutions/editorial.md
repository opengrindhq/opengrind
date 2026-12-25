## Look for each letter

A long sentence can still miss a letter, and one missing letter is enough to make the answer `false`. So the length tells us little. We have to know which letters are there.

The simplest way is to search for each letter of the alphabet in turn. Start with `a` and read the sentence until you find it. Then do the same for `b`, and so on up to `z`. If a search finds nothing, return `false`. If all 26 letters are found, return `true`.

The picture below does this on the second example, which holds every letter but `z`.

<figure data-figure="each-letter"></figure>

This is correct, because no letter goes unchecked. A letter near the end makes its search read almost the whole sentence, and the next search starts again from the front. That is up to 26 reads of the same sentence.

The time is O(26 · n), where `n` is the length of the sentence. The extra space is O(1). Since 26 never changes, this is already linear in `n`. For 1,000 letters it is at most 26,000 letter reads, which is fast enough here.

## Read the sentence once

Each search passes over letters it will need later, and forgets them. We can remember them instead: one read then settles every letter.

Keep a set of the letters seen. A set holds one copy of each item, so adding a letter it already has changes nothing. Its size is therefore the number of boxes filled in the pictures below.

1. Start with an empty set.
2. Read each letter and add it to the set.
3. When the set holds 26 letters, the answer is `true`.
4. If the sentence ends first, the answer is `false`.

The picture below runs this on the third example, `bb`. Watch the count when the second `b` is read.

<figure data-figure="seen-repeat"></figure>

### Why the count decides it

Only 26 different letters can ever enter the set. So a size of 26 means none is missing, and a smaller size at the end means at least one is.

The length can't replace that count. The next picture reads a sentence of exactly 26 letters, with `y` in it twice. The test `doubled-y` catches a check of the length.

<figure data-figure="length-trap"></figure>

Reading only the first 26 letters fails too. Repeats at the front push other letters further back, as the last picture shows. The test `noise-then-alphabet` catches it.

<figure data-figure="late-letters"></figure>

The order of the letters never matters. The test `reverse-alphabet` runs from `z` to `a`, and the answer is still `true`.

### Cost

Each letter is read at most once and added in constant time on average, so the time is O(n). The set never holds more than 26 letters, however long the sentence is, so the extra space is O(1).

Both approaches are linear. This one saves the repeated reads: for 1,000 letters, at most 1,000 letter reads in place of 26,000.

The C++ and Java versions use 26 flags, one for each letter, and a count of the flags set. They read to the end before comparing the count with 26. The Python and JavaScript versions stop as soon as the set is full. The answer is the same, because a letter once seen stays seen.
