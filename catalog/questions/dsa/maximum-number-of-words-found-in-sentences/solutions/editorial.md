## Split each sentence into words

The code gets each sentence as one string of characters. Nothing in it says how many words it holds, so we have to work that out for every sentence.

The most direct way is to build the words. Cut the sentence at its spaces, put the words in a list, and take the length of the list. Do this for every sentence and keep the biggest length.

The picture below runs this on the fourth example. Watch the list under the sentences: a new one is built at every step.

<figure data-figure="split-lists"></figure>

It is correct, and it is short to write. But each list is built only to read its length, then thrown away.

### Cost

Every character is read once, so the time is O(total length), the number of characters in all the sentences together. The list holds a copy of one sentence's words, so the extra space is O(longest sentence).

## Count the spaces and add one

We need the number of words, not the words themselves. The spaces already tell us that number.

Words are separated by exactly one space, and no space stands at either end. So every space has one word right after it. Only the first word has no space before it.

The picture below pairs each space with its word, then shows the word left over.

<figure data-figure="one-more"></figure>

So a sentence with `spaces` spaces has `spaces + 1` words. A sentence with no spaces fits the rule too: it is one word.

Now go through the list. Once a count is beaten, it can't be the answer, because another sentence already has more. So one number is enough to remember: the most words so far. Keeping one value and improving it as you go is called a running maximum.

The picture below runs this on the fourth example. Watch the orange line in the chart. It moves only when a new column rises above it.

<figure data-figure="count-gaps"></figure>

### Why it is correct

After each sentence, `most` is the largest count among the sentences read so far. After the last one, that covers the whole list. Starting at 0 is safe, because every sentence has at least one word, so the first count always replaces it.

### Three ways to get it wrong

- **Forgetting to add one.** This returns the number of spaces. On `single-word` that is 0, but the answer is 1.
- **Picking the sentence with the most characters.** A long word is still one word. On `longest-chars-trap` the longer sentence has 16 letters and one word. The other has four words.
- **Stopping before the last sentence.** On `skip-last-trap` the five-word sentence comes last, so this returns 1.

### Cost

Every character is read once, so the time is O(total length). To count a sentence we read all of it, since any character we skip could be a space.

Only the count for the current sentence and the most so far are kept, so the extra space is O(1).
