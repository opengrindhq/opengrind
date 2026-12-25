## Sort by the digit

The words are out of order, but each one carries its place on its end. The letters tell us nothing about the order. Only the last character does.

So cut the sentence at its spaces and sort the words by their last character. Then cut that character off each word and join the rest with single spaces.

The picture below does this for the first example. Compare each word's digit with the place number under it.

<figure data-figure="sort-then-cut"></figure>

It is correct, because the original sentence is the words in order of position. The digits are all different, so there are no ties to settle.

Sorting takes O(n log n) time at most, where `n` is the length of `s`. The lists of words take O(n) space.

But look at what the sort found. The word with digit 1 ended in place 1, and the word with digit 4 in place 4. The digits had told us that before we started.

### The trap: sorting the whole words

It is easy to call sort on the words as they are. A plain text sort starts at the first letter, and it reaches the digit only when all the letters before it match. The picture below shows what that does to the same sentence.

<figure data-figure="letters-first"></figure>

This slip can hide. The third example, `a2 B1`, still gives `B a`, because a capital sorts before a small letter. The test `b1 a2` catches it. The answer is `b a`, and the wrong code returns `a b`.

## Drop each word into its slot

**A word's digit already names its place, so write the word there at once.** No other word matters to it.

Make one empty slot for each word. For each word, read its digit, cut it off, and write the letters into the slot for that digit. Then join the slots with single spaces.

Digits count from 1, but slots count from 0. So digit `d` means slot `d - 1`. Watch the slots below. They fill in a jumbled order, and that is fine.

<figure data-figure="place"></figure>

### Why it's correct

With `w` words, the digits are exactly 1 to `w`. So every write lands in a real slot. No two words share a digit, so no word is written over another. That makes `w` writes into `w` different slots, and none stays empty.

Forgetting the `- 1` breaks even the smallest case. `Solo1` has only slot 0, and the code would write to slot 1.

### Cost

Splitting, cutting and joining each read every character once, and placing a word takes one write. So the time is O(n), where `n` is the length of `s`. The words and the slots take O(n) space.

A sentence here has at most nine words, so both ways are fast. The second is still the better habit. When each item says where it goes, you don't need to sort.
