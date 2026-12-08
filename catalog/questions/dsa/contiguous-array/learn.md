## Pattern

Running totals and a lookup table. A condition on equal counts becomes a condition on two equal totals.

## Key insight

Two places with the same running total enclose a stretch whose values cancel out. Among the places that share one total, only the first matters, because it gives the longest stretch.

## Questions that lead there

1. Count the 1s and 0s in the whole list. What would make a stretch balanced?
2. Count each 1 as +1 and each 0 as -1. What total does a balanced stretch give?
3. If two places have the same total, what is true of the values between them?
4. For a total that appears three times, which two places give the longest stretch?
5. What do you need to remember about each total as you go?

## Traps

- **Only stretches from the start.** Ask: "Could the best stretch start later in the list?" Let them run `trap-start-only`.
- **Remembering the latest place.** Ask: "Which earlier place with the same total gives the longest stretch?" Let them run `trap-latest-place`.
- **Forgetting the place before the list.** A stretch that starts at index 0 needs a total at place -1. Let them run `mixed-pair`.

## Prerequisites

- Running totals, also called prefix sums, over an array.
- A hash map or dictionary for quick lookups.
