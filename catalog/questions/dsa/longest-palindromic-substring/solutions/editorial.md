## Check every substring

A text that reads the same both ways is called a palindrome. The longest one can start anywhere and end anywhere, so we don't know where to look.

The simplest way is to look everywhere. Cut out every piece, from every start to every end. Read it from both ends toward its middle, and keep the longest piece whose letters all match.

The picture below does this on `cbabba`. The grid has a cell for every piece: its row is the start, its column the end. Each step reads one whole row.

<figure data-figure="pieces"></figure>

It is correct, because no piece is skipped. But it reads the same letters again and again. Row 2 reads all of `abba`. Row 3 then reads `bb` from scratch, though `bb` is the inside of `abba`.

A string of 1,000 letters has about 500,000 pieces, and reading one takes up to 500 comparisons. That is O(n³) time. Cutting out a piece copies it, so it uses O(n) space.

## Expand around each centre

Every palindrome is a mirror image around its middle. Take off its two end letters, and what's left is still a palindrome.

So build them the other way, from the middle out. If a piece is a palindrome and the two letters just outside it match, the longer piece is one too. That takes one comparison, because the inside is already known.

The picture below grows pieces this way on the same string. Watch the two letters just outside the blue piece: green when they match, red when they differ.

<figure data-figure="grow"></figure>

When the two letters differ, stop. Every longer piece with this middle has the same two letters in mirror places. So none of them can be a palindrome.

### Letters and gaps

Which middles are there? `bab` has a letter in the middle. `abba` has none: its middle is the gap between the two `b`s. So we try each letter, and the gap after it. In the code, `parity` is 0 for the letter and 1 for the gap.

The picture below tries them all. It is the same grid as before, but now each step settles a slanted line: all the pieces with one middle. The greyed pieces are ruled out without being read.

<figure data-figure="centres"></figure>

This technique is called expanding around the centre.

### Why nothing is missed

Every piece has exactly one middle, so it lies on exactly one slanted line. We walk each line from its shortest piece, and stop only where everything longer must fail. So the longest palindrome is always reached.

### The trap: forgetting the gaps

Growing only from letters looks complete, since every letter gets its turn. The picture below runs that version on the same string.

<figure data-figure="letters-only"></figure>

A piece grown from a letter gains two letters at each step, so its length is always odd. `abba` has 4 letters and is never reached. The walk returns `bab`, which is 3 long.

### Reading off the answer

The loop stops one step too far, on the pair that failed. So the piece starts at `left + 1`, and its length is `right - left - 1`.

### Cost

There are n letters and n - 1 gaps, so 2n - 1 middles. Each grows at most about n/2 steps, so this is O(n²) time. For 1,000 letters that is about 500,000 comparisons at most, where reading every piece could take over 80 million. We store only a few positions, so it uses O(1) space besides the answer.

A linear method exists, called Manacher's algorithm. It reuses the mirror image of palindromes already found. At this size you don't need it.
