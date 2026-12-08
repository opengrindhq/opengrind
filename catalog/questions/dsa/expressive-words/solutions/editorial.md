## Build every stretch and compare

A word can only grow in one way: each run of the word can stay as it is, or become a longer run of the same letter with three or more letters. So build every string the word can grow into, and check whether any equals `s`.

This is correct, but a word with many runs has many choices for each run, and the choices multiply. With about a hundred letters, that is far too many strings. The time grows exponentially in the number of runs.

## Walk the word and s together

Stretching never changes which letters appear or in what order. So the runs of the word and the runs of `s` must line up one for one. Walk both strings together, one run at a time:

- The letters of the two runs must match.
- If the run lengths are equal, the run is fine.
- Otherwise the run in `s` must have three or more letters, and the run in the word must be shorter. A run in `s` of one or two letters can only be matched exactly.

If every run passes and both strings end together, the word is stretchy. Each word is read once: O(n + m) time per word and O(1) extra space. With at most 100 letters per string and 100 words, there is little work for any approach that reads each word once.

Walk through the first example, `s = aaabbbcc`, with the word `aabbcc`. Its runs are `aa, bb, cc`, and the runs of `s` are `aaa, bbb, cc`. The `aa` run and the `bb` run each grow by one letter to three, and the `cc` run already matches. So the word is stretchy.

In the second example, the word `ppq` fails on its last run. The `q` run would have to grow from one letter to two, and the target run of two letters is too short to reach by growing.
