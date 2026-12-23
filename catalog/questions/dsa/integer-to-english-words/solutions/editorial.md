## Spell each group of three digits

Small numbers are easy to say. A number with ten digits is harder, and a separate case for every length means a lot of code. So look for the part that repeats.

Write `1013000245` with commas: 1,013,000,245. Now read it aloud. You say One, then Billion. You say Thirteen, then Million. Every block between commas is spelled as if it stood alone, and its place only decides the scale word after it.

So we need two things: a helper that spells any block below a thousand, and a loop over the blocks.

### Spell one block

A block has at most three digits. The hundreds digit gives its word and then "Hundred". The last two digits need more care:

- **20 or more:** a word for the tens, such as "Forty", then a word for the ones digit if it isn't zero.
- **10 to 19:** one word for the whole pair, such as "Thirteen".
- **Below 10:** one word for the ones digit, or nothing if it is zero.

The picture below spells the three blocks of our number that aren't zero. Watch the middle column of the tables: only a tens digit of 1 sends us there.

<figure data-figure="one-block"></figure>

Without that column, 15 comes out as "Ten Five" instead of "Fifteen".

### Walk over the blocks

Now cut the blocks off from the left. Divide by a billion: the quotient is the first block, and the remainder is what is left. Then divide the remainder by a million, and then by a thousand. What remains at the end is the last block, which has no scale word.

The picture below runs this on the same number. Watch the thousands block.

<figure data-figure="by-blocks"></figure>

### Why it's correct

The remainder keeps every digit not yet spelled, so each digit lands in exactly one block. The blocks come off from left to right, which is the order we say them in.

A block of zeros must add nothing, not even its scale word. If the code adds the scale word every time, `1000000` starts with a stray "Billion" and ends with a stray "Thousand". The loop checks for a zero block before it adds anything.

That rule has one gap. When `num` is 0, every block is silent and the string would be empty. So we return "Zero" before the loop starts.

### Cost

The input has at most ten digits, so there are at most four blocks, with a few steps for each. That is O(1) time. The word tables have a fixed size and the answer has a limited length, so it is O(1) space.
