## Build each reversed word one character at a time

Reversing one word is easy to picture. The work is in doing it for every word cheaply, without disturbing the spaces or the order of the words.

The simplest way takes the words one by one. Split the line at its spaces. For each word, start with an empty string and put each character in front of the ones before it. The last character read ends up first, so the word comes out reversed. Then join the words with single spaces.

The picture below runs this on `hey! a cat`. Watch the orange boxes: they are characters copied again.

<figure data-figure="add-to-front"></figure>

The answer is right, but a string has no free room at its front. Each new character makes a new string, and everything built so far is copied into it. A word of `n` characters writes 1 + 2 + … + `n` of them.

In the worst case the line is one long word, so this takes O(n²) time. For 50,000 characters that is about 1.25 billion writes. The words and the result take O(n) space.

## Swap from both ends of each word

We can reverse a word without rebuilding it. Its first character belongs where its last one is, and the last belongs where the first is. **One swap puts both in their final place.** Then the same holds for the next pair inside them.

Put `lo` on the first character and `hi` on the last. Swap, move both one place inward, and stop when they meet or cross. Moving two positions toward each other like this is called two pointers.

Strings can't be changed in most languages, so first copy the line into a list of characters. The picture below shows every swap on the same line. The word `a` has no pair to swap, so it gets no step.

<figure data-figure="swap-ends"></figure>

### Finding the words

The swaps need both ends of a word. So walk the line once with `i`, and keep `start`, the position where the current word began.

When `i` reaches a space, the word runs from `start` to `i - 1`. Reverse it, then set `start` to `i + 1`, just after the space. Watch the last step below: no space follows the last word, so the end of the line has to close it.

<figure data-figure="find-words"></figure>

### Why it is correct

`lo` and `hi` are always equally far from the two ends of the word, so the characters there need each other's places. A character alone in the middle is already in place.

Every swap stays inside one word. So no space moves, and no word changes its place in the line.

### Traps

- **The last word.** If only a space ends a word, `abcde` comes back unchanged, as the test `one-long-word` shows. That is why the loop runs one step past the last character.
- **Reversing the whole line.** On `ab cd` that gives `dc ba`, but the answer is `ba dc`. The words must keep their order.
- **Stopping a word at punctuation.** Only a space ends a word. `x1-y2` is one word, and it becomes `2y-1x`.

### Cost

The walk visits each position once, and each character is swapped at most once. So the time is O(n).

The list of characters takes O(n) space. Beyond that list, only a few positions are stored.
