## Build each row from its position

The shape is easy to see and easy to get slightly wrong. The work is to say exactly which characters are on the outline, before writing any code.

**The long way to write it.** Go through the rectangle one character at a time and ask four questions. Is it in row 0? Is it in the last row? Is it in column 0? Is it in the last column? One yes means a star, and four noes mean a space. This is correct. For height 3 and breadth 4 it visits 12 characters and asks up to 48 questions.

**The insight.** All the characters of a row share the same answers to the two row questions. So ask those once per row, not once per character. There are only two kinds of row:

- The top row and the bottom row lie along the outline, so each is a full row of stars.
- Every middle row touches the outline only at its two ends. It is a star, then `breadth - 2` spaces, then a star.

This saves questions, not characters. Both ways write `height * breadth` characters, so neither is faster for large inputs. The gain is code that reads like the shape.

The picture below builds the rows for height 3 and breadth 4. Watch the tints: they say which rule wrote each character.

<figure data-figure="row-by-row"></figure>

**Why it is correct.** Every row is the top one, the bottom one or a middle one, so no row is missed. In a middle row, only the two ends are on the outline, so only they get stars. No row needs to know what another row holds.

Small sizes mostly look after themselves. With height 1, row 0 is both the top and the bottom, and it is written once. With breadth 2, a middle row has 0 spaces between its ends.

**The trap: forgetting the bottom row.** Code that checks only for row 0 treats the bottom row as a middle row. The picture below runs it on height 3 and breadth 3, which is the test `three-by-three`.

<figure data-figure="bottom-row-hollow"></figure>

The top two rows look right, so the mistake shows only at the end. The same test catches code that fills every row with stars, because its middle row has no space.

**The other trap: a breadth of 1.** The left end and the right end are now the same character. The picture below shows `example-3`, with and without a check for this.

<figure data-figure="one-column"></figure>

The number of spaces would be 1 - 2 = -1. Python treats that as no spaces and writes two stars. The loop in the Java code does the same. In C++ and JavaScript, asking for -1 spaces stops the program with an error. So the code sends a breadth of 1 to the full-row case.

**Cost.** Each character is written once, so the time is O(height * breadth). The rows we return hold that many characters, so the space is the same. The answer itself is that long, so no method can do less work.
