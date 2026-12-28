## Walk from every start

A beautiful substring needs two things at once: all five vowels, and letters in order. We don't know where the longest one begins.

So try every start. From each position, walk right while no letter is smaller than the one before it. Collect the letters in a set, which keeps one copy of each. When the set holds five, the walk so far is beautiful, so compare its length with the best.

The picture below does this on `eeiouaeioou`. Each letter sits on its own row, `a` lowest and `u` highest, so letters out of order show as a step down. We call that a drop. Watch the walk lengths under the letters.

<figure data-figure="every-start"></figure>

It is correct, because the longest beautiful substring has a first letter, and we try them all. But neighbouring starts read the same letters again. If the word has 500,000 letters and no drop, that is about 125 billion reads. The time is O(n²). The set never holds more than five letters, so the space is O(1).

## Split the word where the letters drop

Look at the lengths again: 5, 4, 3, 2, 1, then 6, 5, 4, 3, 2, 1. Every walk that starts before the same drop also stops at it. The earliest of those walks contains all the others.

So the word falls into pieces, each running from one drop to the next. Inside a piece the letters are always in order. A piece is therefore beautiful as soon as it holds all five vowels, and one check for each piece is enough.

Keep `start`, the first position of the current piece. Move `end` along the word. When the letter at `end` is smaller than the one before it, the piece is over. Count its different vowels, compare its length if there are five, and begin the next piece at `end`.

The picture below reads the same word. Watch position 5, where the letters step down. The first piece has five letters but no `a`, so it fails. In the walk length row, crossed-out starts are the walks we no longer take.

<figure data-figure="one-pass"></figure>

Reading the word once like this is called a single pass, or a linear scan.

### Why nothing is missed

A beautiful substring can't contain a drop, so it lies inside one piece. If it holds all five vowels, so does the whole piece. The whole piece is in order and at least as long. So the longest beautiful substring is always a complete piece, and we check every piece.

### The traps

**Forgetting the order.** Checking only for five vowels lets a stretch run across a drop. On the same `eeiouaeioou` that returns 11, but the answer is 6. The picture below steps through it.

<figure data-figure="out-of-order"></figure>

**Forgetting the last piece.** No drop comes after it. On `aeiou` there is no drop at all, so code that only checks at drops returns 0. That is why `end` goes one past the last letter.

**Checking for five letters.** `aeeeiiiioooo` has 12 letters in order but no `u`. The answer is 0, so count different vowels, not letters.

### Cost

Each letter is compared once and added to a set once, so the time is O(n). The Python and JavaScript code copies each piece before counting, which takes O(n) space for a long piece. The C++ and Java code fills the set straight from the word, so it needs only O(1).
