## Pattern

Answer "the first item that still satisfies a condition" in a stream, by removing items from the front once they can never satisfy it again.

## Key insight

A value that repeats never becomes unique again. So the front of the line only needs to be checked until it is a value that is unique, and any repeated value at the front can be removed for good.

## Questions that lead there

1. If show counts every value on each call, what does one call cost in a long line?
2. Once a value has appeared twice, can it ever be unique again?
3. Which values in the line can you forget about for good, and which must you keep?
4. When a value is added, which of its earlier copies change status?
5. When the line is empty, what should show return, and why is it safe to check the front?

## Traps

- **Looking only at the front.** A repeated front value hides the unique one behind it. Let them run `trap-skip-repeated-front`.
- **Returning the most recent unique value.** The answer is the earliest one in the line. Let them run `trap-oldest-unique`.
- **Ignoring a repeated add.** A value added again is a repeat, so its count must rise. Let them run `trap-add-repeats-value`.

## Prerequisites

- A queue: add at the back, remove from the front.
- A dictionary or map from a value to a count.
