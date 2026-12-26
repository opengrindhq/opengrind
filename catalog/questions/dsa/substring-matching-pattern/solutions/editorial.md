## Two searches, left to right

The star can stand for anything, so there seem to be endless strings to look for. But the other letters of the pattern are fixed. The star only cuts them into a front part and a back part.

The plain way is to try every substring of `s`. It matches if it begins with the front part, ends with the back part, and is long enough to hold both. A text of 50 letters has 1,275 substrings, and each one's two ends are compared with the two parts. That is O(n² · m) time, where `n` is the length of `s` and `m` the length of `p`.

Most of that work repeats. If the front part sits at one place, we only need to know whether the back part comes anywhere after it. That is a single search. The code calls the two parts `head` and `tail`.

The picture below walks this on the first example. Watch where the second search begins.

<figure data-figure="place-both"></figure>

### Why the first copy is enough

The front part may appear in `s` several times. We could try each copy, but only the first one matters.

All copies have the same length, so the first one to begin is also the first to end. Whatever comes after a later copy also comes after the first. The picture below compares two copies on a small text of its own.

<figure data-figure="first-copy"></figure>

So if any match exists, there is one that uses the first copy. And if the back part doesn't come after the first copy, no other copy can help, so the answer is `false`.

### Empty parts and missing parts

- **An empty part.** With `b*`, nothing comes after the star. A search for an empty string succeeds at once, so the code needs no special case. The pattern `*` alone matches every text.
- **A missing front part.** Then the answer is `false`, and the code must stop there. On `s = "xyz"`, `p = "w*"`, a second search would look for an empty back part, find it, and wrongly say `true`.

### Two ideas that fail

The second search must begin after the front part ends, not where it begins. The next picture walks the wrong version on `s = "aba"`, `p = "ab*ba"`.

<figure data-figure="shared-letter"></figure>

The other wrong idea asks `s` to begin with the front part and end with the back part. The question only asks for a match somewhere inside `s`.

<figure data-figure="whole-string"></figure>

### Cost

Each search tries at most `n` places and compares at most `m` letters at each, so the time is O(n · m). Trying every substring took about `n` times as long. With 50 letters both are instant, so the real gain here is shorter code with less to get wrong. The two parts are copied out of `p`, which takes O(m) space.
