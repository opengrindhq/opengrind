## One pass over the characters

Removing one character is easy. The hard part is removing every copy, wherever it sits, without losing anything else.

Start with the most direct way. Find the first copy of `x` and cut it out. Then search again from the front, until no copy is left.

This gives the right answer, but each cut is slow. The search covers everything before the copy. Closing the gap then moves everything after it. So one cut costs a pass over the whole string.

With many copies that adds up. A million characters that are all `x` need a million cuts, and about 500 billion moves. In the worst case this is O(n²) time.

The extra passes are wasted, because the characters don't depend on each other. **To decide about one character, we only compare it with `x`.** What came before it doesn't matter, and neither does what comes after. So one pass is enough.

Go through `s` once. When a character isn't `x`, add it to the end of `kept`. When it is, leave it out.

The picture below runs this on `s = "banana"` with `x = "a"`. Watch the three crosses. Each `a` gets the same question, and `kept` does not grow at any of them.

<figure data-figure="one-pass"></figure>

Going through a sequence once and keeping only what passes a test is called filtering.

### Why it's correct

Every character is compared with `x` exactly once. A copy of `x` never gets into `kept`, and every other character always does. New characters go on the end, so they stay in the order of `s`.

Three cases need no code of their own:

- When `x` is not in `s`, every character stays and the answer equals `s`.
- When `s` holds nothing but `x`, or is empty, the answer is an empty string.
- A space is compared like any other character. `A` and `a` are different characters, so removing one leaves the other.

### Two near misses

The first one stops asking after it has left out one copy. The picture below runs it on the same string. Watch each later `a` turn red.

<figure data-figure="first-only"></figure>

It returns `bnana` instead of `bnn`. The test `repeated-char` catches it. A library call can do the same: in JavaScript, `replace` with a string changes only the first match, while `replaceAll` changes them all.

The second one ends the loop one character early. The last character is then lost, even when it should stay. On `s = "hello"` with `x = "x"` it returns `hell`. The test `no-occurrence` catches that.

### Cost

Each character is compared once and added at most once, so the time is O(n). No loop can do better, since every character has to be looked at.

`kept` can grow as long as `s`, so the space is O(n). The Python code collects the characters in a list and joins them at the end. The other languages add straight to a string or a string builder.
