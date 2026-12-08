## Pattern

Sort by a computed key, and rely on the sort keeping ties in their original order.

## Key insight

Each number needs one new value, found by relabelling its digits. Sorting by that value gives the answer, as long as equal values keep their input order. A stable sort does that, so the work is computing each value once and not disturbing ties.

## Questions that lead there

1. How many digits does a number have, and what does the relabelling do to each one?
2. Should the new value be compared as text or as a whole number? Why does that matter?
3. When two numbers get the same new value, which one comes first?
4. Which kind of sort keeps equal items in their original order?
5. How many times do you really need to compute each new value?

## Traps

- **Comparing the new values as text.** Ask: "Is 10 before or after 9 as text? As numbers?" Let them run `string-trap`.
- **Breaking ties by the number itself.** Ask: "Should two numbers with the same new value be reordered at all?" Let them run `tie-trap`.
- **Treating the number 0 as having no digits.** Ask: "What is the new value of 0 when digit 0 is relabelled?" Let them run `zero-mapped`.

## Prerequisites

- Sorting with a key function.
- Splitting a number into its digits.
