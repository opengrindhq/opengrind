## Pattern

Build the answer for each element from the best answer for one earlier value, stored in a table.

## Key insight

The best chain ending at an element is one longer than the best chain ending one difference below it. Scanning left to right, each value's chain length is ready before anything above it needs it.

## Questions that lead there

1. For two elements, when can the second follow the first in a chain?
2. If a chain ends at 8 with difference 2, what value must be just before 8 in it?
3. Must that earlier value sit next to 8 in the array, or only come before it?
4. How would you remember the best chain for each value you have seen?
5. With difference 0, the value to look up is x itself. Should it be stored before or after you look it up?
6. What happens to the order if you sort the array first?

## Traps

- **Taking neighbours only.** Ask whether a subsequence has to sit side by side. Let them run `subarray-trap`.
- **Sorting first.** Ask whether sorting keeps the order the subsequence must follow. Let them run `order-trap`.
- **Zero difference.** Ask what a chain with difference 0 looks like, and whether a value can extend itself. Let them run `zero-step-run`.

## Prerequisites

- Subsequences, and how they differ from subarrays.
- A hash map or dictionary for lookups by value.
- Building a result from smaller results already computed.
