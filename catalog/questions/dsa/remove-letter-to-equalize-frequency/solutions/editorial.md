## Remove each position and recount

One letter must go, and the choice isn't obvious. Sometimes a letter with an extra copy should go, and sometimes a letter that appears only once.

The plain way is to try every position. Remove the letter there, count the letters that are left, and see whether the counts all agree. The picture does this on the second example. Watch the rows of the table as they fill.

<figure data-figure="every-position"></figure>

The rows come in equal pairs. Removing the first `m` or the second `m` leaves the same counts.

Each of the n positions means reading about n letters again, so the time is O(n²). For a word of 100 letters that is about 10,000 letters read. The shorter word takes O(n) space. This passes every test. It just repeats work.

## Count once, then lower one count at a time

A removal changes only one thing: the count of that letter goes down by one. Which copy went makes no difference. So we don't need a try for each position, only one for each different letter.

Count the word once. For each letter in it, lower its count by one, check whether the counts agree, and put the copy back.

<figure data-figure="one-each"></figure>

To check, put the counts in a set, which keeps each number once. The word is balanced when the set holds exactly one number. In the code this set is `present`.

### Why it never misses

Every position holds some letter, and we try every letter in the word. Two positions with the same letter leave the same counts. So the tries cover every possible removal, and `false` means that none of them works.

Two details keep each try honest:

- **Leave out a count of zero.** A letter whose last copy is gone is no longer in the word. In `ab`, removing `a` leaves only `b`, which is balanced.
- **Put the copy back.** The next try must start from the counts of the whole word.

### Two shortcuts that fail

The first shortcut always removes the most frequent letter. The test `singleton-at-end` breaks it: in `aabbc` the rarest letter must go.

<figure data-figure="wrong-letter"></figure>

The second shortcut removes nothing and asks whether the counts already agree. The table for `mmnnoo` shows why it fails: its counts agree at the start, and every removal breaks them. The test `already-equal-trap`, with `aabb`, catches it. It is wrong the other way too: the counts of `aaab` differ, but removing `b` leaves a balanced word.

If the counts already agree, the answer is true in only two cases. With one letter, as in `kkkk`, there is nothing to disagree with. When every letter appears once, as in `abcdef`, the removed letter disappears and the rest still have one each.

### Cost

Counting reads each letter once. Then there are at most 26 tries, and each looks at 26 counts. That is at most 676 looks however long the word is, so the time is O(n). The 26 counts take O(1) space.

For 100 letters, that is under 800 small steps instead of about 10,000. Both finish at once at this size. The gap would matter only for longer words.
