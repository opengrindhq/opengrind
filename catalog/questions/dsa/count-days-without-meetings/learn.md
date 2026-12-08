## Pattern

Merge a list of intervals into blocks after sorting them by start, then measure the gaps between the blocks.

## Key insight

After sorting by start, each meeting either reaches into the current block or begins a new one. Keeping the furthest end of the block means each covered day is counted exactly once, and the answer is the total days minus the covered days.

## Questions that lead there

1. Write the simplest method out loud: mark every day. What makes it slow when a meeting can be a billion days long?
2. If two meetings overlap, how many days are they really covering together?
3. Which meeting should you look at next, so the covered days are easy to follow?
4. When a new meeting starts inside the current block, what should the block's end become?
5. When a new meeting starts after the block ends, what happens to the block you were building?

## Traps

- **Adding up lengths.** Ask: "What happens to a day that two meetings both cover?" Let them run `overlap-sum`.
- **Shortening the block.** Ask: "After a short meeting inside a long one, where does the covered stretch end?" Let them run `nested-meetings`.
- **Forgetting the order.** Ask what goes wrong when the meetings come in any order. Let them run `unsorted-starts`.

## Prerequisites

- Sorting a list of pairs.
- Counting the length of a range of whole numbers, both ends included.
