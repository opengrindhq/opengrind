## Try every subsequence

The name suggests a hard search. Each string can make a huge number of subsequences, and we want the longest one that the other string can't make.

The simplest way is to try them all. Every letter is either kept or deleted. So take each choice of letters, build the string it makes, and look for it in the other word. To look, walk through the other word once and tick off the letters in order. Do this for both words, and keep the longest string that only one can make.

The picture below does it for `bat` and `at`. Green means uncommon, and a cross means both words can make it. Watch which box holds the longest green string.

<figure data-figure="every-string"></figure>

Nothing is skipped, so the answer is right. But one more letter doubles the number of choices. A word of `n` letters has `2^n - 1` of them, and each takes O(n) work to build and check. That is O(2^n · n) time and O(n) space. For 100 letters it would never finish.

## Compare the two strings

The longest green string was `bat`, the whole word. That was no accident.

**Start from the longest string anyone could make.** Deleting letters never adds any, so nothing beats the longer of the two words. That word can make itself. So only one thing matters: can the other word make it too?

**When the lengths differ, it can't.** The picture below asks whether `at` can make `bat`. Count the boxes, not the letters.

<figure data-figure="too-long"></figure>

**When the lengths match but the words differ, it still can't.** A word with no letter to spare can only make itself at that length. Here are `star` and `moon`.

<figure data-figure="same-length"></figure>

**When the words are equal, nothing is uncommon.** Any choice of letters in one works in the other.

<figure data-figure="twins"></figure>

So the whole search becomes one comparison. If the strings are equal, return `-1`. Otherwise return the larger length.

### Near misses

Comparing only the lengths is not enough. On `cat` and `dog` that returns -1, but the answer is 3.

Another slip is to return -1 when one string is a subsequence of the other. `abcde` can make `ace`, so `ace` is shared. But `ace` can't make `abcde`, and the answer is 5.

### Cost

Checking whether two strings are equal reads each letter at most once, so this is O(n) time. It stores nothing that grows with the input, so it is O(1) space.
