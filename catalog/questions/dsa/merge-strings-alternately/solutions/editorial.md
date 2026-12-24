## Walk both words in step

Taking turns is easy while both words have letters. The hard part is the end: the words can have different lengths, and either one can be the longer.

### Go position by position

Look at which letters the answer uses. First come the two letters at position 0, then the two at position 1, and so on. The letters that go in together sit at the same index of their own word. So one loop over the positions covers both words.

At each position `i`, do two things:

1. If `word1` has a letter at `i`, add it.
2. If `word2` has a letter at `i`, add it.

The picture below runs this on the fourth example, `lamp` and `go`. A letter gets its colour when it is taken. A place with no letter turns grey. The brace at `out` marks what the current position added. Watch positions 2 and 3, where `word2` has already ended.

<figure data-figure="walk"></figure>

The leftover letters need no code of their own. When a word has ended, its check fails and it adds nothing. The other word's letters then follow one another, which is just what the question asks for.

Here we use one index because both words move forward together. The same method is often called two pointers, one in each word, both moving in the same direction.

### How far the loop must go

The loop has to reach the end of the longer word, and that can be either one. A tempting shortcut is to count the positions of `word1` only. The picture below tries it on the same words with their places swapped, `go` and `lamp`.

<figure data-figure="one-count"></figure>

It loses the end of `word2`. Joining the letters with a ready-made pairing function, such as Python's `zip`, has a similar fault. It stops with the shorter word, so `stone` and `ab` give `satb` instead of `satbone`.

So take the larger of the two lengths as the count. Here is the right loop on `go` and `lamp`.

<figure data-figure="longer-count"></figure>

### Why it's correct

The loop visits every position of both words, so each letter is added exactly once. Positions go up, so each word keeps its own order. At one position `word1` is always checked first, so its letter goes in first. The two checks also mean the code never reads past the end of a word.

### Cost

Write `n` and `m` for the two lengths. The loop runs once for each position of the longer word and adds at most two letters each time. All `n + m` letters are added once, so the time is O(n + m). The answer holds the same `n + m` letters, so the space is O(n + m). Beyond the answer, only the index and the count are stored.

The code collects the letters in a list or a string that can grow, and returns them as one string. In some languages, adding to a normal string copies it every time, which is slower on long words.
