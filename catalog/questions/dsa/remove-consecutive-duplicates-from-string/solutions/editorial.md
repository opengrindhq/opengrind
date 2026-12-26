## One pass that builds the answer

Deleting a letter from a string is slow, because every letter after it has to move. And a long run needs many deletions.

The simplest way does exactly that. Find two equal letters side by side, delete the second, and close the gap. Repeat until no such pair is left. A run is a stretch of equal letters side by side, and this shrinks each run to one letter, so it is correct.

But take 100,000 equal letters. That needs 99,999 deletions, and each one can move everything after it. Closing the gaps takes about 5 billion moves. In general it is O(n²) time.

We don't have to delete at all. Build the answer in a new list, `kept`, and add only the letters that belong there. Then nothing ever moves.

Each run must leave one letter, so keep its first and skip the rest. How do we know that a letter is the first of its run? Compare it with the last letter kept:

- **Nothing is kept yet, or the two differ.** A new run starts here, so add the letter.
- **They are equal.** The run already has its one letter, so skip this one.

The picture below runs this on `aabbbcdd`. Watch the arrow while the `b`s go by. It stays on the same `b`, so the third `b` is skipped just like the second.

<figure data-figure="one-pass"></figure>

### Why it never misses

The last letter kept is always equal to the letter just before the new one in `s`. If that letter was added, it is the last one kept. If it was skipped, it was equal to the last one kept. So the check always tells whether the new letter continues the run.

### The trap: checking every letter kept

A letter can come back later as a new run. In `abab` no two equal letters are side by side, so all four stay. A version that keeps each letter only once returns `ab`.

<figure data-figure="every-letter-check"></figure>

### The trap: dropping both letters

A run shrinks to one letter. It doesn't vanish. On `aabbc`, a version that also takes out the kept letter returns `c`, not `abc`.

<figure data-figure="pair-cancels"></figure>

### The trap: ignoring case

`a` and `A` are different letters. Lowercase them before comparing, and `aAaA` shrinks to `a`.

<figure data-figure="case-ignored"></figure>

### The first letter

At the start there is no last letter kept. The code checks that `kept` is empty first, so the first letter always goes in. On `z`, that is all that runs.

### Cost

Each letter is read once and compared with one other, so the time is O(n). `kept` can hold every letter of `s`, when no two equal letters are side by side. That is O(n) space.
