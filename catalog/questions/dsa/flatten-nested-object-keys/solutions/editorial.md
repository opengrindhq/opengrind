## Open one level per pass

A value sits deep in the text, but its entry needs every key above it. By the time you read the value, those keys are far behind.

The simplest way is to work from the outside in. First read the text into nested lists of key and value pairs. Then go over the top list and open each object. Its entries take its place, with its key and a dot put in front of theirs. Repeat until no object is left.

The picture below runs this on the fourth example. Watch `b`: its object is empty, so opening it leaves nothing.

<figure data-figure="open-levels"></figure>

The order stays right, because each object is opened exactly where it stood.

But the entry for `d` was finished before the first pass, and every pass still copied it.

Let `n` be the length of the text, `m` the number of keys and `h` the deepest nesting. There is one pass for each level below the top, and each list has at most `m` entries. Keys and values are short here, so this is O(n + h × m) time and O(h × m) space. Can we write each entry the moment we read its value?

## One pass with a stack of prefixes

A leaf's path is the path of the object it sits in, plus its own key. So we never need to look back for keys. We only need the current object's path, written down when that object opened. Call it the object's prefix.

Several objects can be open at once, and the one that opened last closes first. A stack fits that: you add and take only at the top. Read the text once:

- **An opening brace** adds a prefix: the top prefix, the key that led here, and a dot. The top object has no key, so its prefix is empty.
- **A closing brace** takes the top prefix off.
- **A quoted text** is a key if no key is waiting. Otherwise it is a leaf.
- **A number, `true`, `false` or `null`** is a leaf. It ends at a space, a comma or a closing brace.

For a leaf, write the top prefix, the waiting key, `=` and the value as it stands in the text.

The picture below reads the same example. Watch the stack when an object closes: the next key gets the right path with no extra work.

<figure data-figure="one-scan"></figure>

### Why it is correct

The top prefix always belongs to the innermost object still open. An opening brace makes it so for the new object, and a closing brace brings back the one outside. Every key belongs to that innermost object, so prefix plus key is its full path.

Each leaf is written once, when it is read. That gives the order of the text. An empty object adds a prefix and takes it off, and writes nothing.

### Slips to avoid

**Not taking the prefix off.** On `{"m":{"n":{"o":1},"p":2},"q":3}`, `p` would be written as `m.n.p`. Its path is `m.p`.

**Cutting the text at every comma, colon and brace.** A string value can hold all of them, as in `"x, y"`. Read a quoted text to its closing quote.

**Reading a number up to the comma.** In `8080 ,` that keeps the space. Stop at a space, a tab or a line break too.

A recursive function can do the same walk, with one call for each open object. But objects can nest 1,000 deep, and some languages stop calls at about that depth. The stack has no such limit.

### Cost

Let `L` be the length of the whole answer and `P` the total length of all the prefixes built. Each character is read once, each prefix is built once and each entry is written once. That is O(n + L + P) time.

A key has at most 10 characters, so a prefix has O(h). At most `h` prefixes are on the stack, which makes O(h²) space, plus O(L) for the answer.
