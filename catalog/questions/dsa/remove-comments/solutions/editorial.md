## Scan once with a flag

Taking a comment out of one line is easy. The trouble is that a block comment can hide a line break, so two source lines become one output line.

The simplest idea is to clean each line on its own. Read it from the left, drop what the comments cover, and output what remains. The picture below runs that on the fourth example. Watch the `c` in line 1.

<figure data-figure="each-line-alone"></figure>

It goes wrong at the first line break. Line 0 ends inside a block, but line 1 is read as plain code. Its `//` should mean nothing, yet it takes the rest of the line, `c` included.

So a line can't be read without knowing how the line before it ended. Two things must live longer than one source line:

- `in_block`, a flag that says whether we are inside a block comment.
- `current`, the output line being built.

With those two, one scan is enough. At each position, look at the next two characters:

- **Inside a block,** only `*/` counts. It ends the block, and we step past both characters. For anything else, skip one character.
- **Outside a block,** `//` ends this source line and `/*` opens a block. Any other character joins `current`.

At the end of a source line, check the flag. If it is off, the output line is finished: add it to the answer unless it is empty, and start a new one. If it is on, keep `current` for the next source line.

The picture below runs this on the same example. Watch `current` at the end of line 0: it still holds `a`, and `c` joins it in line 1.

<figure data-figure="scan"></figure>

### Why it's correct

The scan goes from left to right, so it always meets the comment that starts first. While that comment is open, no other marker is looked for. That is the rule in the question.

An output line ends only at a line break that no block hides. The flag tells us exactly that at each source line's end.

### Three easy mistakes

- **Stepping one character past `/*`.** Then the `*` is read again, and `/*/` closes the comment it just opened. The second example, which starts with `/*/`, catches this.
- **Skipping two characters at a time inside a block.** That can jump over the `*` of the real `*/`. In the first example, the block then never closes.
- **Dropping lines of spaces.** Only an empty line is dropped. A line that holds only spaces stays.

### Cost

Let L be the total number of characters, counting each line's end as one. The scan never moves back, and each step does a fixed amount of work. So the time is O(L). `current` and the answer hold at most the characters we keep, so the space is O(L).

This way of reading, where a little remembered state decides what the next character means, is called a state machine. Here it has two states: inside a block, and outside.
