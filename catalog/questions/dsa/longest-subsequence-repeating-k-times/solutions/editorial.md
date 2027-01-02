## Check every string of each length

The answer is not written anywhere in `s` as one piece. Its copies are spread out, with other letters between them. So we can't read it off. We have to guess a string and check it.

Checking one string is easy. Write it `k` times in a row, then look for those letters in `s` from left to right. Always take the earliest one left, since that leaves the most of `s` for the rest. The string fits when every letter is found.

Which strings are worth checking? A letter that is in `s` fewer than `k` times can't be used. And an answer of some length uses `k` times that many letters, so it has at most `n / k` letters. The constraint `n < 8 * k` makes that at most 7.

So build every string of the kept letters up to that length, and check each one. The picture below does this on the last example, where `s` is `ababcab` and `k` is 2. Each step checks one more level of the tree.

<figure data-figure="every-string"></figure>

It never misses the answer, but it wastes work. Once `aa` has failed, `aaa` and `aab` have no chance, and it checks them anyway.

With `m` kept letters there are `m` strings of one letter, `m²` of two, and so on. Each check reads `s` once. Seven letters give almost a million strings, which is too many reads of a string 2,000 long. Storing one level takes as many strings as the level holds.

## Grow only the strings that fit

If a string repeats `k` times, so does every string made of its first letters. Just leave the last letters out of each copy. So the answer can be reached one letter at a time, through strings that all fit.

Read it the other way too: when a string fails, every longer string that starts with it fails. There is no reason to check any of them.

So start from the empty string and add each kept letter to it. Keep the strings that fit, add each letter to those, and go on until none is left. Cutting off a failed beginning like this is called pruning. Going one length at a time is a breadth-first search.

In the picture below, watch what happens under `aa` and `bb`. Each one fails, and the strings under it are crossed out without a check.

<figure data-figure="grow"></figure>

Ten strings are checked here, not fourteen. The gap grows fast. On `qwertyqwerty` with `k = 2` it is 384 checks against 55,986.

### Why the answer is right

No string that fits is ever skipped, because all its beginnings fit and were extended. So the last level with a string in it holds every longest string. Among those we keep the one latest in the alphabet.

That tie needs care. On `ababcab` both `ab` and `ba` fit, and code that stops at the first longest string returns `ab`. The answer is `ba`.

Counting letters is not a check. On `bbaa` with `k = 2`, `a` and `b` both appear twice, which is enough for `ba` twice. But `baba` needs an `a` before the second `b`, and there is none. The answer is `b`.

### Cost

Say `V` strings repeat `k` times, counting the empty one. Each is extended by at most `m` letters, and `m` is at most 7. Each check reads `s` once, so the time is O(m · V · n). We store the strings that fit, at most 7 letters each, and one string of copies, at most twice as long as `s`. That is O(V · L + n) space, where `L` is the answer's length.
