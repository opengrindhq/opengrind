## List every valid string, then index into the list

We know the position we want, but not which string stands there. The simplest way is to make every valid string in order and count along.

Build each string one letter at a time. At every place try `a`, then `b`, then `c`, and skip the letter that was just used. When a string has `n` letters, put it at the end of the list.

The picture below runs this with `n = 2` and `k = 4`. Watch the row at the bottom: it fills in alphabetical order.

<figure data-figure="every-string"></figure>

The order comes for free. At every place the smaller letter is tried first, and everything under it is finished before the next letter starts. This way of searching is called depth-first search.

If the list is shorter than `k`, there is no such string, so return the empty string.

The list holds `3 × 2^(n - 1)` strings: three choices for the first letter, then two at each later place. For `n = 10` that is 1,536 strings, which is fine. But each extra letter doubles the work. That is O(n × 2^n) time and space, all to use one string.

## Count the strings in each group and skip whole groups

String `k` has exactly `k - 1` strings before it. So the task is to skip `k - 1` of them, and we can skip many at once.

Strings with the same first letter sit together in the list. After that letter, every place has exactly two allowed letters. So each first letter leads a block of `2^(n - 1)` strings, and all three blocks are the same size.

Divide the number to skip by the size of a block. The quotient is how many whole blocks to pass, so it picks the letter. The remainder is still to be skipped inside the next block. There the same rule picks the next letter, from the two that are allowed, with blocks half as big.

The picture below runs this with `n = 3` and `k = 7`. Watch the first step rule out two rows with one division.

<figure data-figure="pass-blocks"></figure>

Three divisions replace a list of twelve strings.

### Why it is correct

Every block we pass lies wholly before the answer, because the number to skip is at least its size. We never pass too few, because the remainder is smaller than one block. After the last letter a block is one string, so the remainder is 0. Exactly `k - 1` strings were skipped.

The check for "no such string" comes first, and its edge matters. With `n = 2` there are six strings, so `k = 6` still has an answer, `cb`. Return the empty string only when `k` is larger than the total.

Block sizes are the other trap. Suppose we count three letters at each later place. With `n = 3` and `k = 4`, the second letter then leads a block of 3 instead of 2. That version returns `aca`, but the answer is `acb`.

### Cost

There is one short step for each letter: a division, a remainder and a choice between two letters. That is O(n) time. The answer itself takes O(n) space, and the rest is a few numbers.
