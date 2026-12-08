## Pattern

One window that slides along the array, with a count of what is inside it.

## Key insight

If a window is good, every smaller window inside it is good too. So the right end only moves forward, and the left end only moves forward when the window goes bad. Each element is added once and removed at most once.

## Questions that lead there

1. How many subarrays does the array have? Which of them do you really need to look at?
2. If a subarray is bad, what can you say about the longer subarrays starting at the same place?
3. When you add one element, which counts can break the rule?
4. How far does the left end need to move to fix that one count?
5. How often does each element enter the window, and how often does it leave?

## Traps

- **Dropping one element when shrinking.** Ask: "Is the element you dropped the one that went over?" Let them run `shrink-trap`.
- **Treating k as 1.** Ask: "How many copies of a value are allowed when k is 2?" Let them run `reset-trap`.

## Prerequisites

- Arrays and index arithmetic.
- Hash maps for counting.
- Why a single pass over the array can cover all subarrays.
