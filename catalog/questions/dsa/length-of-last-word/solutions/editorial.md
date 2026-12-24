## Scan from the end

The final word is easy to see and easy to miss in code, because the string may end in spaces.

The first idea is to split the string at every space and measure the last piece. On `"alpha beta gamma   "`, nothing stands after the last space. So the last piece is empty, and the answer comes out as 0 instead of 5.

A split that treats a run of spaces as one gap gets the right answer. But it copies every word of the string to measure one of them. That is O(n) time and O(n) space.

The final word is the one nearest the right end. So start there and move left, and the other words never have to be read. The walk has two parts:

1. **Skip the spaces.** Move `end` left until it is on a letter. Only spaces stand after it, so this is the last letter of the final word.
2. **Cross the word.** Move `start` left from the same place until it is on a space, or before the string.

Now `start` is one place before the word, so the length is `end - start`, with nothing to add.

The picture below runs this on `"owls fly  "`. Watch `end` stop on the `y` and stay there. Then the blue letters grow behind `start`, and they are the count.

<figure data-figure="scan"></figure>

### Why it is correct

Everything right of `end` is a space, so no later word was skipped. Everything between `start` and `end` is a letter, so it is all one word. The space at `start` shows that the word doesn't go on further left.

Sometimes there is no such space. If the string begins with its final word, `start` runs off the left side. The picture below shows this on `"sky "`.

<figure data-figure="only-word"></figure>

So the second loop checks `start >= 0` before it reads a character. A loop that stops at position 0 instead, with `start > 0`, returns 2 here. The answer is 3.

The first loop needs no such check. The string always has a word, so `end` always meets a letter.

### Cost

Both parts only move left, and `start` goes on from where `end` stopped. So the walk is never longer than the string, plus one step: O(n) time. It is often much shorter, because it stops at the space before the final word. Besides the string, only two positions and the length are stored, so the space is O(1).
