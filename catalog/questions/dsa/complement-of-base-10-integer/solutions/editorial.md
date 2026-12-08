## Flip the characters of the binary text

Write `n` in binary, swap each `0` and `1` in the text, and read the new text back as a number. For 12, the text is `1100`. Swapping gives `0011`, which reads as 3. This is correct and easy to check, but the text is as long as the binary form, so it takes O(log n) extra space. Time is O(log n) as well.

## Flip against a run of ones

Only the bits up to the highest 1 are flipped. Build a run of ones with the same length as the binary form. Each `1` in that run lines up with a bit of `n`, and combining the two flips every bit that `n` has.

For 12, the binary form has four bits, so the run is `1111`. Combining `1100` with `1111` gives `0011`, which is 3. The run is the number 2 to the power of the bit length, minus 1. The bit length of 12 is 4, so the run is 15, and `15` combined with `12` gives 3.

Zero is the only number with no bits. Its binary form is a single `0`, so its complement is 1, and the code returns that directly.

Finding the bit length takes one step per bit, so the time is O(log n). The extra space is a fixed handful of numbers, so the space is O(1).
