## Collect the digits, then convert

The number may have spaces and a sign before it and other characters after it, and it may be too big for the answer to hold. Take the reading first.

A number here comes in a fixed order: spaces, then at most one sign, then digits. So the code is three stages in a row, sharing one position `i`. Each stage takes the characters it knows and leaves `i` on the first one it doesn't. The reader never goes back.

The picture below runs this on `"  +17 apples"`. The digits go into a list, one at a time. Watch the pointer `i`: every stage picks up where the one before stopped.

<figure data-figure="collect"></figure>

If the list is empty, no digit was read, and the answer is 0. Otherwise join the digits into a number, apply the sign, and clamp it. To clamp is to replace a number outside the range with the nearest bound.

### The trap

A sign must be followed by a digit straight away. Skipping spaces again after the sign looks harmless, but on `"- 4"` it returns -4. The answer is 0, because the space ends the reading before any digit.

### Cost

Each character is looked at once or twice, so the time is O(n). The list holds every digit, which is O(n) space. The conversion is a worse problem: the string can hold 200 digits, and a 64-bit integer holds only about 19. This version needs a number type that can take them all.

## Cap the value while reading

We don't need the list. When a new digit arrives, the digits already read move one place left, so the number becomes `value × 10 + digit`. One running value is enough.

That value still outgrows any fixed-size integer. Here is the way out: **once it passes the range, the exact number no longer matters.** More digits only make it bigger, so the answer is already the bound. We can put a smaller number in its place, as long as that number also gives the bound.

So after each digit, cap the value at 2^31. The picture below runs this on `"  -91283472332 kg"`. Watch the last two rows, where the sum passes the cap.

<figure data-figure="capped"></figure>

### Why the cap loses nothing

A value that never passed 2^31 is exact. A value that did pass it stays at the cap, because the cap times ten is past the cap again. At the end the sign and the clamp turn the cap into the right bound: -2^31 with a minus, 2^31 - 1 without.

The cap is 2^31 and not 2^31 - 1, because the range reaches one further on the negative side. With the smaller cap, `"-2147483648"` would come out one too high.

### The trap

Keep the sum in a 64-bit integer. In a 32-bit one, `"2147483648"` goes wrong on its last digit: 214748364 × 10 + 8 is one past the top of the range. It can wrap around to -2147483648, and the answer comes out negative. This is called overflow. With the cap, the sum never passes 2^31 × 10 + 9, which fits easily in 64 bits.

### Cost

One pass over the string is O(n) time. The position, the sign and the value are all we store, so it is O(1) space.
