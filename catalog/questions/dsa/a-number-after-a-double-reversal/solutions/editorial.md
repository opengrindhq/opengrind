## Turn the number around twice and compare

Turning a number around writes its digits backwards. The only digits that can go missing are zeros that end up in front, which happens when the number ends in a zero. Turn `num` around to get `first`, then turn `first` around to get `second`, and check whether `second` equals `num`.

Why this works: the first turn drops the trailing zeros, if any. The second turn cannot bring them back, because they are no longer in the number. If `num` ends in a nonzero digit, nothing is dropped, and two turns restore it exactly. The number zero is the one exception that comes back on its own.

So the answer is `true` exactly when `num` is zero, or when its last digit is not zero.

Walk through `4070`:

- Turn it around: the digits are 0, 7, 0, 4 read backwards, and the leading zero is dropped, so `first` is 704.
- Turn 704 around: `second` is 407.
- Compare 407 with 4070: they differ, so the answer is `false`.

For `1234`, `first` is 4321 and `second` is 1234, so the answer is `true`.

Each turn works digit by digit, and a number up to 10^6 has at most seven digits. That is O(log num) time, and in practice a constant number of steps. It stores only a few integers, so the space is O(1).
