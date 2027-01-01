## Pattern

One pass over the array from its end, with a set of the values still needed.

## Key insight

A new element can only cross off its own value. So one lookup per operation is enough, and the first moment nothing is needed gives the answer.

## Questions that lead there

1. Show `question`. Which element does the first operation take? Do we have any choice?
2. If we can't choose what to take, what is left to work out?
3. How could you check after each operation with no cleverness at all? Show `recheck`, then step through it.
4. Look at the middle column of the table. Which elements are searched again, and which one is new?
5. When one new element arrives, which of the missing values can it change?
6. So what could we keep between operations in place of searching again? Show `cross-off`, then step through it.
7. What happens when the 5 is taken? And when the 2 comes up a second time?
8. Those two cross nothing off. Why do they still count as operations?
9. Why can't the answer be smaller than the count when the last value is crossed off?

## Traps

- **Counting a repeat as a new value.** Ask: "You hold two elements, both 2. Have you got a 1?" Let them run `repeat-at-end-trap`.
- **Counting only the elements that helped.** An element that crosses nothing off still costs an operation. Let them run `big-values-front`.
- **Collecting every value in a set and stopping when its size is `k`.** Values above `k` fill it too. Let them run `first-value-deepest`.
- **Starting from the front.** Operations can only reach the end first. Let them run `first-value-deepest`.

## Prerequisites

- Looping over an array backwards.
- A set: adding, removing and looking up a value in about constant time.
