## Build the whole tape

We want one letter, but the string only says how to write the whole tape. The simplest way is to do what it says. Add each letter, copy the tape at each digit, then read position `k`.

The picture below does this for the fourth example, `s = "ab3c2"` with `k = 12`. Watch the last row too. It keeps only the length after each character.

<figure data-figure="build"></figure>

This is correct, and handy for checking small cases. But every digit at least doubles the tape. A string of 100 characters can stand for more than a billion billion letters, and no memory holds that. Time and space are both O(L), where L is the length of the finished tape.

## Find the length, then walk back

The last row of that picture never needed the tape. A letter adds 1 to the length, and a digit `d` multiplies it by `d`. So the final length comes from `s` alone.

Now look at the last digit. It wrote copies that all read the same. A position in any copy therefore has the same letter as the same place in the first copy. We can move there and forget the other copies.

That gives a way to undo the string from its end, one character at a time. Keep the length left, `size`, and the place we follow, `t`. Counting from zero makes the sums simple, so `t` starts at `k - 1`.

- **A digit `d`:** divide `size` by `d`, which gives the length of one copy. Then `t mod size` is the place inside the first copy.
- **A letter:** it was the last one added, so it sits at place `size - 1`. If `t` is there, this letter is the answer. If not, take the letter off, and `size` drops by 1.

The picture below runs this on the same example. Follow the arrow at each digit: `t` moves, but the letter under it stays the same.

<figure data-figure="walk-back"></figure>

### Why it's correct

After each step, the letter at `t` on the shorter tape is still the letter we were asked for. The place `t` is also always inside what is left. The remainder puts it there at a digit, and a letter is only taken off when `t` comes before it. When one letter is left, `t` must be on it, so the walk always finds an answer.

### The trap at a digit

It is tempting to subtract one copy's length instead of taking the remainder. That works for a digit 2, where at most one whole copy comes before the position. With a 3, two whole copies can come before it. The picture below makes that mistake on the same example.

<figure data-figure="one-subtraction"></figure>

The test `trap-three` catches it as well: `"ab3"` with `k = 5`.

### Cost

We read the string once forward and once back, with constant work for each character. That is O(n) time for a string of `n` characters. Only `size` and `t` are kept, so the space is O(1). The length can pass the 32-bit range, so `size` needs 64 bits. JavaScript's ordinary numbers are not exact that far, so its code uses `BigInt`.
