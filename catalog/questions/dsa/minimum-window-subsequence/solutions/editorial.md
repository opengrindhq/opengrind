## Scan forward from every possible start

Every piece of `s1` that works begins with a letter equal to the first letter of `s2`. So try each such start. From a start, match the letters of `s2` one at a time, moving right through `s1` and taking the first letter that matches each time. The first moment all of `s2` is matched gives the earliest end for that start. Greedy matching finds that earliest end, so the piece from this start is the shortest one starting here.

Keep the shortest piece over all starts, and the leftmost on a tie. Each start may scan to the end of `s1`, so this is O(n^2) time and O(1) extra space. With 20,000 letters that is too slow.

## Table of latest starts

Keep one number for each prefix of `s2`: the latest place in `s1` where that prefix can start and still be matched by the letters read so far. For a fixed end, a later start means a shorter piece, so the latest start is the one to keep.

Scan `s1` once. For each letter, first set the empty prefix's start to the current place. Then, for each prefix length from longest to shortest, if the letter matches the prefix's last letter and the shorter prefix has a start, copy that start into the longer prefix. Going backwards keeps each shorter prefix's value from before this letter. When the full `s2` matches at the current letter, the piece runs from the stored start to here.

Walk through the first example, `s1 = "xxhelloworld"` and `s2 = "hlo"`. The first `h` at position 2 sets the one-letter start to 2. The `l` at position 4 carries it to the two-letter prefix. The `o` at position 6 completes it with start 2, giving the piece from 2 to 6: `hello`. A later `o` at position 8 gives a longer piece and loses.

This takes O(n * m) time and O(m) space, which is at most 2 * 10^6 steps here.
