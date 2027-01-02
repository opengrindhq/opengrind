## Try every length, longest first

There are many orders in which to delete letters, so it is hard to see which moves to make. But the order never matters. Only the letters left at the end do.

Deleting works from the end, so each string is left with its own first few letters. When all three are equal, they have also kept the same number. So there is only one thing to choose: how many letters to keep.

Say the strings have `total` letters, and each keeps `keep` of them. Every other letter is deleted, one move each. That is `total - 3 × keep` moves, so keeping more letters is always cheaper.

So try the longest length first, which is the length of the shortest string. Cut all three to that length and compare them. If they differ, try one letter fewer. The first length that works is the answer.

The picture below runs this on `stream`, `street` and `string`. Watch the cost go up by three with each letter given up.

<figure data-figure="lengths"></figure>

Length 0 is never tried, because no string may become empty. If even length 1 fails, the answer is `-1`.

Let `n` be the length of the shortest string. There are up to `n` lengths to try, and each one copies and compares up to `n` letters of each string. That is O(n²) time, and O(n) space for the copies.

## Keep the shared start

The first approach keeps reading the same letters. It checks `s`, `t` and `r` again for every length it tries.

Write the strings one under another and read one position at a time. If the three letters are equal, all three strings can keep them. At the first position where they differ, stop. Any longer result would have to include that position, so none can work.

The letters before the stop are the longest start that all three share. This is called the longest common prefix.

<figure data-figure="columns"></figure>

The picture stops at position 3, where `string` has `i` and the other two have `e`. Each string keeps `str`, and the crossed letters are the moves.

### When the shortest string ends

The search also stops when a string has no letters left. The picture below shows this on `kite`, `kitchen` and `kit`. All of `kit` is kept, and only the other two strings lose letters.

<figure data-figure="short-string"></figure>

So check the position against the shortest length before reading a letter. In Python and Java, reading past the end of a string is an error.

### When nothing is shared

The first letters may already differ. No move can change that, because deleting a first letter would leave that string empty. So the answer is `-1`.

<figure data-figure="no-start"></figure>

Without this check, the formula gives the total number of letters, as if every string could be emptied.

### Why it is correct

The final string must be a start of all three, and the shared start is the longest one there is. Keeping more letters means fewer moves, so nothing beats it.

All three strings must be compared. On `ab`, `ab` and `ac`, the first two share `ab`, and the formula would give 0. The third string shares only `a`, so the answer is 3.

### Cost

Each position up to the length of the shortest string, `n`, is read at most once, with three letters to compare. So the time is O(n). Only a few numbers and letters are stored, so the space is O(1).
