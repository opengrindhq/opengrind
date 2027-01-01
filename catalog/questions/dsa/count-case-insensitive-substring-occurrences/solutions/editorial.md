## Compare letter by letter

Two things make a plain search miscount here. The same letter can look different, as `A` and `a` do. And one match can begin before the last one ends.

The simplest way tries every start. Lay `sub` under `parent` there and compare letter by letter, ignoring case. Stop at the first difference. If all the letters agree, add one to the count.

Let `n` be the length of `parent` and `m` the length of `sub`. The last start that leaves room for `sub` is `n - m`. When `sub` is longer than `parent`, there is no start at all, and the count stays 0.

The picture below looks for `aNA` in `AbaNana`.

<figure data-figure="every-start"></figure>

It is correct, because no start is skipped. The matches at 2 and 4 share the letter at position 4, and both count.

Each of the `n - m + 1` starts compares at most `m` letters. That is O(n × m) time and O(1) extra space. But the case is changed inside the innermost loop. One letter of `parent` can have its case changed up to `m` times, once for each start that covers it. On 100,000 letters with a `sub` of 100, that is about 10 million comparisons, with two case changes each. In Python, this runs past the time limit.

## Compare each window

A letter's lower case never changes, so there is no need to work it out again at every start. Put both strings in lower case first, and call them `p` and `s`. Now equal letters look equal, and case is out of the way.

What is left is a plain question at each start: is the piece of `p` that begins here equal to `s`? The piece is as long as `s`. It is often called a window, because it slides along `p` one place at a time.

The picture below runs this on the same strings. Watch the purple piece: it moves by one place, even after a match.

<figure data-figure="each-window"></figure>

### Why nothing is missed

Every occurrence has its own start, somewhere from 0 to `n - m`. We test each of those starts exactly once. So each occurrence is counted, and none is counted twice.

### The built-in count falls short

Most languages can count or find a string for you, so a shortcut is tempting: lower both strings, then call the built-in count. Python's `count` resumes after the whole match, though. This is what it does.

<figure data-figure="jump-past"></figure>

It returns 1, and the right answer is 2. On `AaAaA` with `aa` it returns 2, and the right answer is 4. After a match, the next start to try is one place on, not `m`.

### Cost

Changing the case takes one pass over each string, O(n + m). Then each of the `n - m + 1` starts compares at most `m` letters, so the time is O(n × m). That is the same bound as before. The gain is that the case work leaves the inner loop, and the language's own string comparison does the rest quickly.

The two lower-case copies take O(n + m) space.

With `m` at most 100, this is fast enough. For a much longer `sub`, the Knuth-Morris-Pratt search (KMP) finds every overlapping match in O(n + m) time. It works out from `s` alone how far to slide after a mismatch or a match.
