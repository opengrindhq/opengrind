## Count the 1 characters

Counting the ones by hand means writing `n` in binary and reading every digit. The question is how much of that reading the code can skip.

The most direct code skips nothing. It turns `n` into its binary text, `binary`, and counts the `1` characters in it. Python's `format(n, "b")`, Java's `Integer.toBinaryString(n)` and JavaScript's `n.toString(2)` all write that text.

The text has one character per bit, so this is O(log n) time and O(log n) space: at most 31 characters here. It is correct, but it builds a string only to read it back, and it leaves the real question unanswered: how do you read one bit of a number?

## Test each bit position

A bit can be read without any text. `(n >> position) & 1` shifts `n` right by `position` places, so the bit at that place lands in the ones place, and `& 1` keeps only that bit: 1 or 0. Add it to `count`.

`n` is at most `2^31 - 1`, so its bits sit in positions 0 to 30. Checking all 31 positions finds every 1.

The trap is checking one position too few. A loop over 30 positions never reads bit 30, so the test `top-bit-thirty`, which is `2^30`, comes out 0 instead of 1.

This is always 31 passes and one counter. That is O(log n) time in general, always 31 passes here, and O(1) space. But it pays for every position, zeros included. The first example, 21, has three ones, and 28 of the 31 passes find a 0.

## Clear the lowest set bit

Taking one away from `n` changes only its lowest 1 and the zeros under it. So ANDing the two clears exactly that 1, and the loop can jump straight from one 1 to the next.

Subtracting one in binary works like a borrow. The lowest 1 becomes 0, every 0 under it becomes 1, and every bit above it stays as it was. Take 20, which is `10100`. Its lowest 1 is in the fours place, and 19 is `10011`.

So `below = n - 1` agrees with `n` above the lowest 1, and from that bit down the two never both hold a 1. `rest = n & below` keeps a bit only where both have it: every 1 above, nothing from the lowest 1 down. That is `n` with its lowest 1 gone. Each pass adds one to `count` and sets `n` to `rest`.

The picture below runs it on the first example, `n = 21`, which is `10101`. In each step, compare the top row with the bottom one: exactly one 1 is gone. The bottom row then becomes the next step's top row.

<figure data-figure="clear-lowest"></figure>

### Why it is right

Each pass removes one 1 bit and changes nothing else. So after each pass, `n` holds one fewer 1, and `count` holds how many have been removed. The loop stops when `n` is 0, which has no ones left. At that point `count` is the number of ones `n` started with. `n` is positive, so the loop runs at least once.

### The traps

A loop that runs only while `n > 1` looks safe, since a lone 1 seems to need no work. But the ones place is the lowest bit, so a 1 there is always the first one cleared. `n` can only be exactly 1 if it started as 1. On the test `one` that loop never runs and returns 0.

Swapping AND for OR or XOR breaks the step. `n | below` keeps every 1 of both, and `n ^ below` keeps the bits that differ, so neither removes just the lowest 1.

### Cost

The loop runs once per 1 bit, so it takes O(k) time, where k is the number of ones. That is 3 passes on 21, against 31 for the bit test. The worst case is `max-value`, `2^31 - 1`, with 31 ones: then it does as much work as the bit test, never more. It keeps only `count`, `below` and `rest`, so it takes O(1) space.
