## Make the moves one at a time

A move at one place changes what later moves can do. So it looks as if we must choose the moves, and their order, with care.

The plain way is to make them. Look for a letter with a copy on both sides, delete the nearest copy on each side, and look again. Stop when no move fits. The picture below does this on the first example.

<figure data-figure="by-hand"></figure>

This gives the right length, and the next part shows why any order does. But it is slow, because every move reads the string again to find the nearest copies.

Take 200,000 copies of one letter. They need about 100,000 moves, and this code reads the remaining string twice for each. That comes to about 20 billion letters read. With only 26 letters, a letter to pick always turns up near the front. So a move costs a few reads of the string, and up to n/2 moves make it O(n²) time. The list of letters takes O(n) space.

## Count the copies of each letter

Forget where the letters stand, and watch only how many copies one letter has. Every move takes that count down by two. In the next picture, watch where the count gets stuck.

<figure data-figure="how-low"></figure>

An odd count ends at one, and an even count ends at two. So the count alone says how many copies stay.

A move on one letter never deletes another letter. So count each letter, add 1 for an odd count and 2 for an even one, and return the sum. A letter that never appears adds nothing.

<figure data-figure="each-letter"></figure>

### Why it never misses

Two things have to hold: we can get this low, and we can't get lower.

**We can get this low.** With three copies or more, a middle copy has a copy on each side, whatever stands between them. So a move always fits, until one or two copies are left.

**We can't get lower.** A move keeps the copy it picks, so a letter never disappears. It also deletes exactly two, so an even count can never become one.

Neither reason mentions the order of the moves. Any order ends at the same length.

### Two shortcuts that fail

One shortcut keeps two copies of every letter that repeats. The test `three-same` breaks it. The other keeps one copy of every letter, and `four-same` breaks that.

<figure data-figure="two-shortcuts"></figure>

### Cost

Counting reads each letter once, so the time is O(n). For 200,000 letters that is 200,000 reads instead of about 20 billion. There are at most 26 counts to keep and add up, whatever the length, so the extra space is O(1).
