## Pick the smallest each time

For each position from the left, find the smallest value in the rest of the list and swap it into place. This sorts any list, and it is correct here. It makes about n^2 / 2 comparisons. At 300 values that is about 45,000 checks, which is quick, but it ignores that there are only three values.

## Count each value, then write the list

Count the 0s, 1s and 2s. Then write the 0s, the 1s and the 2s back into the list in that order. It is linear in time and uses three counters, so the extra space is O(1). It reads the list twice, once to count and once to write. That is not wrong, and at this size it is fast.

## Three zones in one pass

Keep two edges: low marks where the zeros end, and high marks where the twos begin. The scan position mid moves through the unknown middle between them.

- A zero at mid is swapped with the value at low, then both low and mid move on. The swapped-in value was already checked, so it is safe to move on.
- A one at mid is left alone, and mid moves on.
- A two at mid is swapped with the value at high, and high moves back. The value that came in is unchecked, so mid does not move.

Take the list 2, 0, 1, 0. The first value is a two, so it is swapped with the last value: 0, 0, 1, 2. The next two values are zeros, and each is swapped into the front zone. The one is passed over, and mid passes high. The answer is 0, 0, 1, 2.

The time is O(n), since each step moves low, mid or high, and mid and high together cover the list once. The extra space is O(1).
