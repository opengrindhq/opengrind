## Pattern

Fixed-size sliding window with running difference parity.

## Key insight

A window starting at index i is the only window that can fix nums[i] without disturbing earlier elements. Therefore, flip decisions are forced from left to right. Tracking flip boundaries in a sliding window avoids rewriting all k elements on every flip.

## Questions that lead there

1. Can any window starting after index 0 change the value at index 0?
2. Once the first element is fixed, how does the remaining subarray look?
3. What is the time complexity of physically flipping k elements each time?
4. How long does a flip starting at index i remain active?
5. How can we check the effective state of nums[i] in O(1) time?

## Traps

- **Rejecting the final valid window.** When i + k equals n, the window fits exactly; rejecting it fails `last-window-needed`.
- **Ignoring trailing zeros.** Failing to return -1 when a zero remains near the end fails `two-elements-no-answer`.
- **Letting a flip outlive its window.** With k = 1 a flip ends on the very next index; forgetting to expire it fails `alternating-k-one`, and expiring one step late fails `back-to-back-windows`.
- **Assuming parity of total flips suffices.** Forgetting that flips expire after k steps fails `all-zeros-odd-impossible`.

## Prerequisites

- Greedy decision ordering (left-to-right elimination).
- Difference arrays or fixed-size sliding window tracking.
