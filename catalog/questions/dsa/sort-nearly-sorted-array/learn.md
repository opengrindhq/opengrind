## Pattern

A min-heap over a sliding range. Each output slot can only draw from a few nearby positions, so only those values need to wait in the heap.

## Key insight

A slot's value is at most `k` places further along the array. So once you have read that far, the value is among those read and not yet written, and it is the smallest of them.

## Questions that lead there

1. Show `question`. The 20 is at position 3. Where does it belong, and how far is that?
2. You could just sort everything. What does that ignore?
3. Show `first-slot` up to the array. Slot 0 takes the smallest value of all. Where could that value be now?
4. Show the near and the far positions. How many values are near enough, 2 or 3? Why?
5. So which value goes in slot 0? Show the last stage.
6. Now slot 1. Which one extra position could its value come from?
7. After each output, which values are you holding on to?
8. You need the smallest of them every time. What keeps it at hand without checking them all?
9. Show `waiting-values`, then step through it. When is the 20 read, and which slot needs it?
10. The array has run out, but the heap hasn't. What do you do with what is left?
11. What if the heap started with only `k` values? Show `one-short`, then step through it. Which slot goes wrong first?

## Traps

- **A heap one short.** The learner starts with k values, not k + 1. Ask: "Positions 0 to k: how many is that?" Let them run `swap-pair-trap`.
- **Reading a value twice.** The loop starts at position k, which is already in the heap. Ask: "Which position did you read last before the loop?" Let them run `rising-five`.
- **Forgetting what is left.** The loop ends with the array, and the last k + 1 values are never written. Let them run `falling-six`, where no value is written at all.

## Prerequisites

- Arrays, and reading them from front to back.
- Heaps: adding a value, and taking out the smallest.
- Why adding to a heap of `k` values costs O(log k).
