## Read the parts in order

The word `success` can sit in an entry that isn't a successful record. So we can't just look for a word. We have to check everything around it too.

A valid entry has very little freedom. It is always the same five parts in the same order: `{`, `"status"`, `:`, the status word, and `}`. Only the word can change, and only between two values. The rest of the freedom is the whitespace around the parts.

So read an entry from the left:

1. Skip any spaces, tabs and line breaks.
2. Check that the text goes on with the next part. If it doesn't, the entry is invalid, and we stop.
3. Cut that part off and repeat.

After the fifth part, only whitespace may be left. Then the entry counts under the status word we read.

The picture below reads two entries. The word in the first one is fine, so watch what happens right after it.

<figure data-figure="read-parts"></figure>

The first entry shows why the count waits until the end. Its status is `"failed"`, but a second member follows, so it is invalid and not failed.

### Cost

The list of parts never grows. Each part we cut off copies the rest of the entry, at most a few times per entry. So the time is O(total length of entries). The copy needs O(length of the longest entry) space.

This is correct, but it is a lot of code for one fixed shape. Every step is a chance to slip.

## Match each entry against the valid record form

The shape never changes, so we can write it down once and let a library do the reading. A text pattern like this is called a regular expression.

Our pattern is the five parts again. Between them, and at both ends, goes `[ \t\r\n]*`, which means any amount of whitespace, or none. The word is written `(success|failed)`. The round brackets make the library hand back the word it found.

The picture below matches the three entries of the second example.

<figure data-figure="whole-entry"></figure>

If an entry doesn't fit, it is invalid. If it fits, the word can only be `success` or `failed`, so one comparison picks the count.

### Why the whole entry must fit

It is tempting to search for the word alone. The picture below runs that check on the two entries we read by hand.

<figure data-figure="word-anywhere"></figure>

The right check asks for a full match: `fullmatch` in Python, `matches` in Java, `regex_match` in C++. In JavaScript, `^` and `$` tie the pattern to the two ends. Then nothing can hide before, after or between the parts.

Two shortcuts also fail:

- **Comparing with one exact text.** `{"status":"success"}` has no space after the colon and is still valid.
- **Using a JSON parser and looking at the result.** It turns `\u0065` into a letter and may quietly drop a repeated key. Here the text must hold the letters as written, and the one member only once.

### Cost

The pattern has a fixed size, and no character can be both whitespace and the start of a part. So the library never has to try many ways to fit an entry. The time is O(total length of entries).

We keep three counts. While matching, the library tracks only one entry, at most 100 characters, so the space is O(1).
