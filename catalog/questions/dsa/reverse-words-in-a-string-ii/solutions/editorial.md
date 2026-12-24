## Copy the words out and back

The words must change places, but they have different lengths. In `do a flip`, the space for `do` is too small for `flip`. So we can't swap one word with another directly.

The simplest way around that is a second list. Cut the sentence into words at the spaces, reverse the order of the words, and write them back over `s`. The picture below does it on `do a flip`.

<figure data-figure="copy-out"></figure>

The order is right, and the time is O(n) for `n` characters. But the second list holds every letter again, so the extra space is O(n). The question forbids that. The tests only look at the final list, so they pass this version anyway.

We need to move the characters inside `s` itself.

## Reverse all, then reverse each word

One kind of move is easy in place: reversing a stretch. Swap its first and last characters, move both ends inward, and stop when they meet. It needs no second list.

So reverse the whole list. The last word is now first, which is the order we want. The words also land in the right places, whatever their lengths. Only one thing is wrong: each word is spelled backwards.

A second reversal of the same letters puts them back. So reverse each word again, one at a time, inside its own stretch.

The picture below shows each reversal. Watch the colours: the first step moves every word, and the later steps only fix the letters inside one.

<figure data-figure="two-rounds"></figure>

### Find where each word ends

To reverse a word, we need its first and last positions. Walk `i` along the list and keep `start`, where the current word began. When `i` reaches a space, the word runs from `start` to `i - 1`. Reverse it, and set `start` to `i + 1`.

The picture below starts just after the whole list was reversed.

<figure data-figure="find-words"></figure>

### Why it is correct

The first reversal sends each word to the place it needs, because everything after it now comes before it. Each word is then reversed twice in all, and two reversals cancel out. Every space is moved only by the first one, so each still stands between two words.

### Two traps

The last word has no space after it. A loop that acts only on spaces never fixes it: on `trap-last-word-not-reversed`, `ab cde` becomes `cde ba`. So `i` takes one more step, to `n`, and the end of the list counts as the end of a word.

The second trap is reversing up to `i` instead of `i - 1`. That pulls the space to the front of the word. On the same test, the result starts with a space, then runs the two words together as `cdeab`.

### Cost

Each character is swapped at most twice: once with the whole list, and once inside its word. The walk reads each position once. So the time is O(n).

The swaps happen inside `s`, and we keep only a few positions. The extra space is O(1).
