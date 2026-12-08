## AND every number in the range

Start with `left` and AND in each number up to `right`. The answer is right by definition, but the range can hold two billion numbers, so this is O(right - left) time and O(1) space. It is fine for a few thousand numbers and too slow for a range like `1` to `2^31 - 1`.

## Shift the ends together

Look at the top bit where `left` and `right` first differ. Between the two ends the count passes through a number with that bit at 0 and another with it at 1. So that bit, and every bit below it, is 0 in the AND. The bits above the first difference are the same at both ends, and they are set in every number between them.

The loop finds that first difference. Shift both numbers right by one bit and count the shift. Repeat until they are equal. The shared value holds the bits above the difference, so shift it back left by the number of shifts to put those bits in their real places.

Walk through `left = 12`, `right = 15`, the first example, whose answer is 12.

- 12 is `1100` and 15 is `1111`. They differ, so shift both: 6 (`110`) and 7 (`111`). One shift.
- Still different. Shift again: 3 (`11`) and 3 (`11`). Two shifts.
- Equal. Shift the 3 back left by two: `11` becomes `1100`, which is 12.

The loop runs once per bit, so O(log n) time and O(1) space.
