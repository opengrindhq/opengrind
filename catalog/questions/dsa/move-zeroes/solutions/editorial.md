## Bubble each zero to the back

Walk the list and swap a zero with the non-zero value just after it. Keep walking, and repeat the walk until no swap happens. Swapping only a zero with a non-zero value keeps the non-zero values in their order, so the result is right.

Every walk can move each zero by one place, so this takes up to n walks of n steps each: O(n²) time, O(1) space. At the limit of 10,000 values that is about 50 million steps, which this limit allows, but the work grows with the square of the list length, so it does not scale.

## Copy out and back

Collect the non-zero values in order, then write them back to the front of the list, followed by zeros. This is O(n) time, but it needs a second list of up to n values. The task asks for no copy, so this is a useful first idea to say aloud, not the final answer.

## Write position

Keep a write position, the next free spot at the front. Walk the list once. Each non-zero value is copied to the write position, and the position moves forward. Non-zero values are never moved backwards, so their order is kept.

When the walk ends, every place from the write position onward is set to zero.

Walking `[4, 0, 2, 0, 7]`: 4 is copied to place 0, 2 to place 1, and 7 to place 2. The write position is now 3, so places 3 and 4 become zero. The answer is `[4, 2, 7, 0, 0]`.

This is O(n) time and O(1) space. Each non-zero value is written once, and each zero is written once at the end.
