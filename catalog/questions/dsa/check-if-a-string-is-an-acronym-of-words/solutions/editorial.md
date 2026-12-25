## Compare the first letters in one pass

The task sounds like one question, but it is three. The right letters must be there, in the right order, with none missing and none left over.

The direct way is to build the acronym yourself. Take the first letter of every word, join them into a new string, and compare that string with the target. It is correct. But it stores a letter for every word and reads the whole list, even when the first word already gives the wrong letter.

You don't need the new string. The word at position `i` can only give the letter at position `i` of the target. So each word needs one comparison, and nothing has to be stored.

Before comparing letters, compare the lengths. Each word gives exactly one letter, so if the number of words and the number of letters differ, the answer is false.

The picture below runs this on `["quiet", "rain", "on", "tin"]` with the target `qrot`. The target is written down the left side, so each row is one comparison. Watch the grey letters: they are never read.

<figure data-figure="in-order"></figure>

### Why the lengths must match

It is tempting to skip the length check and compare until something runs out. The picture below does that for `["one", "two"]` with the target `ott`.

<figure data-figure="leftover"></figure>

Both comparisons match, but the last `t` comes from no word. The same thing happens the other way round. For `["bat", "bee", "bug"]` with the target `bb`, the word `bug` is never compared. The answer to both is false.

The length check also keeps the loop safe. Without it, the loop over the words would read past the end of `bb`.

### Why each letter must be in its place

Another wrong check only asks whether every letter of the target starts some word. The picture below tries it on `["ant", "bee", "cat"]` with the target `cba`.

<figure data-figure="any-order"></figure>

All three letters are found, but in the wrong order. This check can't count either: it would accept `aaa` for the single word `apple`.

### Why the answer is right

If every comparison matches, the target has the right letter at every position. The lengths match too, so it has no other positions. It is exactly the first letters in order.

If one comparison fails, the target has a wrong letter at that position. No later word can repair it, so the check stops there and returns false.

### Cost

There are `n` words and at most one comparison for each, so the time is O(n). How long the words are makes no difference. The pass keeps only a position, so it needs O(1) extra space.

Building the acronym first is O(n) time as well. What the comparison saves is the O(n) space for the new string, and the rest of the list after a letter that doesn't match.
