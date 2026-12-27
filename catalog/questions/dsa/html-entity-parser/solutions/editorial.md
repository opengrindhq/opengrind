## Scan once and match codes

Finding a code is easy. The hard part is that one of the six codes stands for `&`, and every code starts with `&`. So a decoded character can look like the start of another code.

The first idea is to replace one code at a time: every `&amp;`, then every `&quot;`, and so on. The picture below does that on `&amp;quot;`. Only the first five characters are a code, so the answer is `&quot;`. Watch what the second replacement finds.

<figure data-figure="in-turn"></figure>

The second replacement found a code that the first one had made. Each replacement reads what the last one wrote, so new and old text get mixed up.

So keep the two apart. Read only from `text`, and write only to `out`. A character we write can never become part of a code, because we never read it.

The picture below walks the same text this way. Watch the `&` from the first step. It ends up in front of `quot;` again, but only in `out`.

<figure data-figure="walk"></figure>

### What happens at an ampersand

A code can only start at an ampersand, so any other character is copied at once. At an ampersand, we need to know if one of the six codes starts right there.

The codes are 4 to 7 characters long. So take the next 4 characters, then 5, 6 and 7, and look each piece up in a table of the codes. The picture below shows every look on `&pi;&amp;`. Its first ampersand starts no code on the list, and its second one does.

<figure data-figure="pieces"></figure>

If a piece is a code, write its character and jump past the whole piece. If none is, copy only the ampersand and move one place. A bigger jump could skip a real code: in the picture, the longest piece that failed already covers part of `&amp;`.

The Python and JavaScript versions look up the four pieces. The C++ and Java versions compare the text with each of the six codes instead. Both ask the same thing: does a code start here?

### Why it is right

Every code in `text` starts at an ampersand, and the walk stops at each one that isn't inside a code already decoded. No code has an ampersand inside it, so a jump never skips the start of another. No code is the beginning of another either, since each ends at its only semicolon. So at most one of them fits.

A code is replaced only when all of it is there. `&amp` without its semicolon matches nothing and is copied. So is `&AMP;`, because capital letters are different characters.

### Another way that works

Replacing in turn can be saved by its order: do `&amp;` last. None of the other five characters can start or finish a code, so nothing is decoded twice. That is correct for this list, with six passes over the text. The single walk doesn't depend on any order, so it still works if the list changes.

### Cost

Each step moves forward at least one place, so there are at most `n` steps for `n` characters. At an ampersand, a step looks at four pieces of at most 7 characters, which is a fixed amount of work. That gives O(n) time. The answer is never longer than the text, so `out` takes O(n) space.
