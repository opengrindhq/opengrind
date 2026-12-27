## Scan once with a stack of open tags

A `<` doesn't always mean the same thing. It can start a tag, or it can be plain text inside a CDATA section. And when an end tag does arrive, it must close the right start tag.

Leave CDATA aside for a moment and look at the tags alone.

### Counting is not enough

The simplest check is a count: add one for a start tag, take one away for an end tag. If the count ends at zero, every tag has closed.

The picture below tries that on two tags that cross. A closes while B is still open inside it. Watch the count miss it.

<figure data-figure="count-only"></figure>

The count is right, but it has forgotten which tags are open. We need their names, and their order.

### Only the newest open tag can close

When an end tag arrives, which start tag may it close? Only the newest one still open. Closing an older one would leave the newer one open inside a finished pair.

So keep the names of the open tags in a pile. A start tag puts its name on top. An end tag must find its own name there, and takes it off. Here is the crossed snippet again.

<figure data-figure="crossed"></figure>

A pile where you add and take only at the top is called a stack.

### A CDATA section is one jump

Now put CDATA back. If every `<` is taken for a tag, a CDATA section looks like a tag with a very strange name.

<figure data-figure="misread"></figure>

So at each `<`, check for `<![CDATA[` before anything else. If it is there, find the first `]]>` after it and jump past it. Nothing in between is read, so nothing in there can open or close a tag.

### The whole scan

Read from the left. What stands at the current position decides the step:

1. **No tag is open.** The only thing allowed is the first start tag, at the very beginning.
2. **Not a `<`:** plain text. Move on by one character.
3. **`<![CDATA[`:** jump past the first `]]>`.
4. **`</`:** an end tag. Its name must be on top of the stack, and comes off.
5. **Any other `<`:** a start tag. Its name must be 1 to 9 capital letters, and goes on top.

If the `]]>` or `>` we look for isn't there, the answer is `false`.

The picture below runs this on the fourth example. Watch the CDATA step: it holds an end tag for A, and A stays open.

<figure data-figure="walk"></figure>

### Before and after the outer pair

The stack is empty at two moments: before the first tag, and after the outer pair closes. An empty stack alone can't tell them apart, so the flag `closed` does. Once it is set, any further character makes the snippet invalid.

<figure data-figure="outside"></figure>

When the scan ends, check the stack once more. On `<A><B></B>` no step fails, but A never closes. So the last line returns `true` only if the outer pair closed and the stack is empty.

### Why it is correct

The rules leave one way to read each position, so the scan never guesses. Each end tag has one possible partner, and it is always on top of the stack. A mismatch is therefore final.

### Cost

Every step moves forward past the characters it has just read. A name is read once to find it and once more to check it. So this is O(n) time. If tags keep opening, the stack holds most of the snippet: O(n) space.
