## Grow the string as you read it

The string is defined by its own block lengths. That sounds circular: to write the next digit, you seem to need a string you haven't written yet.

A slow way adds one digit at a time. Before each digit, it cuts everything so far into blocks again, to see whether the last block is full. That goes over the whole string for every digit. For 100,000 digits it is about 5 billion steps, or O(n²) time.

The recounting is wasted work, because the string already holds the answer. **The digit at position `i` is the length of block `i`.** So one digit tells you a whole block, and you never measure anything.

What is the block made of? Blocks alternate, so it is whichever digit the block before it was not. Length and digit together fix the block completely.

The start `1, 2, 2` holds two full blocks: `1` and `22`. Their lengths are the digits at positions 0 and 1. The digit at position 2 is the first one whose block isn't written yet, so begin reading there.

The picture below grows the first 10 digits. Watch the orange digit: it is read once, and it gives the length of the blue block added at the end.

<figure data-figure="grow"></figure>

This needs two positions in the same string. One is the digit being read, and the other is the end, where new blocks go. Two positions moving the same way like this are called two pointers.

### Why it never gets stuck

The reader could only stop if it caught up with the end. It starts on the last of three digits, and reading that one adds two more. After that, each step uses up one digit and adds at least one. So there is always an unread digit waiting.

Every block is right for a simple reason. Its length is copied from the string itself, and its digit is the only one that can follow the block before.

### Stop the count at n

A block can hold two digits, so the last one may run past `n`. Those extra digits must not be counted. The picture below makes that mistake on `n = 4`.

<figure data-figure="past-n"></figure>

The fourth and fifth digits form one block, `11`. Only the fourth is among the first four. Counting everything returns 3, but the answer is 2.

The trap is easy to miss, because `n = 10` and `n = 20` both end exactly where a block ends. In Java, leave room in the array for the extra digit too.

### Cost

Each digit is written once, read at most once, and counted at most once. That is O(n) time. The string is kept while it grows, with at most two digits past `n`, so it is O(n) space.
