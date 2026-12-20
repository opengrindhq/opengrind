## Check every piece from both ends

The palindromes hide among the pieces, and a string of n letters has about n²/2 pieces. Two rules decide the count. Every single letter reads the same both ways, so it counts. And the same letters at two places are two pieces, so both count.

The plain way checks every piece. Compare its two end letters. If they match, step both ends in and compare again. If the two ends meet with no pair that differs, the piece is a palindrome.

The picture below runs this on the first example, `abaab`. The grid has a cell for every piece: its row is the start, its column the end. Each step settles one cell, green for a palindrome and red for a piece whose letters differ somewhere. Watch the piece from 0 to 3, `abaa`: its ends match, then `b` and `a` differ. The purple cell, `ba`, will make that same comparison again.

<figure data-figure="every-piece"></figure>

There are n(n + 1)/2 pieces, and a walk can take n/2 comparisons. A string of one repeated letter is the worst case: every walk goes all the way in. So the time is O(n³) and the space O(1).

The waste is in the walks. Checking `baab` compares `b` with `b`, then `a` with `a`. But `aa` is a piece of its own, and gets the same comparison again. A walk past the two ends of a piece repeats the walk of the piece inside it.

## Grow outward from each middle

Take a piece of three letters or more. It is a palindrome exactly when its two end letters match and the piece inside them is a palindrome. So palindromes that share a middle nest inside each other. Start at the middle and grow out a pair at a time. Each matching pair is one more palindrome, for one comparison. The first pair that differs ends that middle for good: every longer piece round it holds that pair.

A palindrome of odd length has a middle letter. One of even length has a middle gap between two letters. A string of n letters has n letters and n − 1 gaps, so 2n − 1 middles.

In the grid, the pieces that share a middle lie on one slanting line, where start + end is the same. The picture below grows from each middle in turn, walking its line from the middle out. Watch the gap between places 2 and 3: `aa`, then `baab` for one more comparison. And watch the letter at 2: one pair out, `b` and `a` differ, so `abaab` is crossed out without a check.

<figure data-figure="middles"></figure>

### Why it counts each palindrome once

Every piece has exactly one middle, its line in the grid. Growing from that middle reaches the piece unless some pair inside it differs, and then it is not a palindrome. So each palindrome is found once, from its own middle, and counted once. Two equal palindromes at different places have different middles, so both count.

### The traps

Growing only from letters misses the even palindromes. On `xyyx` it finds the four letters but not `yy` or `xyyx`, and returns 4. The answer is 6.

Keeping the palindromes' texts in a set counts each text once. On `bbbb` that gives 4: `b`, `bb`, `bbb` and `bbbb`. But each place counts, so the answer is 10.

### The cost

Each middle costs one comparison for each palindrome it finds, plus one for the pair that stops it. That is 2n − 1 middles plus the answer, and the answer is at most n(n + 1)/2, when every letter is the same. So the time is O(n²) in the worst case. The space is O(1): a few indices and two counts.
