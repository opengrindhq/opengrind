## Scan one run at a time

You can't write a run's length until you know where the run ends. And the characters don't tell you in advance.

Counting how often each character appears doesn't help. In `[a, b, a]` the two a's are separate runs, and the answer is `[a, b, a]`. Only neighbours count.

So measure one run at a time. Keep `start` on the run's first character. Move `end` right while the characters are equal to that one. It stops at the first different character, or just past the end of the list.

Now `end` is the position just after the run, so the run's length is `end - start`. Write the character. If the length is more than one, write its digits too. Then move `start` to `end` and repeat.

The picture below runs this on the first example, one character per step. Watch the new list: it grows only when a run ends. Watch the single `y` too, which gets no count.

<figure data-figure="scan"></figure>

Using two positions like this, one at each end of a stretch, is called two pointers. Writing a list as characters and lengths is called run-length encoding.

### Why nothing is missed

Each run starts exactly where the one before it stopped. So no character is skipped, and none is counted twice.

The last run has no different character after it. That is why the inner loop also checks `end < len(chars)`. The run is written after that loop, so the last one is written like all the others.

### Two mistakes

**A count after a lone character.** On `[a, b, b]` the answer is `[a, b, 2]`, not `[a, 1, b, 2]`.

**A count of ten or more as one character.** A tempting shortcut takes the character `0` and counts up by the length. It works up to nine. The picture below runs it on ten a's and two b's.

<figure data-figure="symbol-count"></figure>

Turn the length into text instead, and add each character of that text. Ten becomes `1` and `0`.

### Cost

`end` only moves right, and it passes each of the `n` characters once. A run never writes more characters than it has: two equal characters write two, and ten write three. So the whole method takes O(n) time.

The new list holds at most `n` characters, so it is O(n) space.
