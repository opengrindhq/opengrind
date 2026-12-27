## Replace one key at a time

Every bracket pair needs a value, but the values sit in a separate list. We have to bring the two together.

The simplest way is to start from the list. Take each known key, look for its bracket pair everywhere in the text, and write the value in its place. A pair still in brackets at the end has an unknown key, so one last pass turns it into `?`.

The picture below runs this on the first example. Watch the blue rows: each one is the whole text, read again for one more key, and once more for the pairs left over.

<figure data-figure="key-by-key"></figure>

It is correct. We search for the key with its brackets on, so `(a)` never matches inside `(ab)` or in plain letters. Values hold no brackets, so a replacement never makes a new pair.

But every known key costs a pass over the text, even a key the text never uses. With 100,000 keys and 100,000 characters, that is up to 10 billion characters read. For `k` keys and a text of length `n`, the time is O(k × n). Each pass writes a new text, which takes O(n) space.

## Scan once with a lookup table

Turn the search around. A known key can't tell us where it stands in the text. But a bracket pair does tell us which key it needs: the key is right there between the brackets.

So all we need is a quick way to go from a key to its value. Put `knowledge` in a hash map, a table that finds the value for a key in about the same time however many keys it holds. Then read the text once, from left to right:

- At a letter, copy it and move on by one.
- At an opening bracket, find the closing one and look up the key between them. Write its value, or `?` if the table doesn't have it. Go on after the closing bracket.

The picture below runs this on the first example. Each piece of the text and the piece written for it share a tint.

<figure data-figure="one-scan"></figure>

The pieces are written in the order they are read, so joining them gives the answer.

### Why nothing is missed

Each step starts either at a plain letter or at an opening bracket. After a pair, we go on past its closing bracket, so the letters of a key are never copied as text. Pairs never nest, so the first closing bracket is always the right one. Every character is therefore part of exactly one piece.

### The near miss

An unknown key must become `?`, not its own name. The picture below shows a version that writes the key when the lookup finds nothing. It fails on `x(zzz)y`, where only `a` is known.

<figure data-figure="echoed-key"></figure>

### Cost

Building the table reads every known key and value once. The scan reads each character of the text a fixed number of times. So the time is O(n + the total length of `knowledge`), on average.

The table and the pieces of the answer take the same order of space. The answer can be longer than the text, but by a fixed factor at most, since a value has at most 10 letters. Collect the pieces in a list and join them once. In some languages, adding to a string copies all of it each time.
