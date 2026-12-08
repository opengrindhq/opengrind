## Climb, then descend

Walk from the left while each value is strictly smaller than the value after it. The walk stops at the first place where the list stops rising. That place is the only possible peak, and it must be strictly inside the list: if the walk never left the first value, nothing rises; if it reached the last value, nothing falls after it. Either way the answer is `false`.

Otherwise, keep walking while each value is strictly bigger than the one after it. The list is a mountain only if this descent reaches the last value.

Take `arr = [5, 8, 6, 3, 1]`. The climb goes 5, 8 and stops at 8 because 8 is not less than 6. The peak, index 1, is inside the list. The descent goes 8, 6, 3, 1 and reaches the last index, so the answer is `true`.

Now take `[1, 4, 4, 2]`. The climb goes 1, 4 and stops, because the next 4 is not strictly bigger. The descent from that 4 cannot take a single step, because the next 4 is not strictly smaller. It stops at index 1, not at the last index, so the answer is `false`.

Each value is looked at a fixed number of times. The time is O(n) and the extra space is O(1).
