## Pattern

Walk the list once. Keep the values still waiting on a stack, and let each new value answer the ones it is larger than. Store the answers in a map, so the other list can look them up.

## Key insight

A value still waiting has met nothing larger since. So the waiting values fall from oldest to newest, and the newest is the smallest. A new value checks the newest first and stops at the first one that is larger.

## Questions that lead there

1. Show `question`. What is the answer for 3? Why isn't it 8?
2. What is the simplest way to find the answer for one value? Show `scan-each`, then step through it.
3. Which two values walk to the same 6?
4. If both lists are long, how many steps can all the scans take together?
5. Turn it round. When 6 is read, which earlier values does it answer?
6. Suppose 8 and 3 are both waiting. Could a value that came after 3 and is still waiting be larger than 3? Why not?
7. So which waiting value should a new value check first, and when can it stop? Show `waiting-stack`, and step to the end of the walk through nums2.
8. Which values are still on the stack now? What is their answer?
9. How does nums1 get its answers without another scan? Step through the end of `waiting-stack`.
10. How many times can one value go on the stack, and come off? Show `skipped-looks`, and ask why each cross is safe.

## Traps

- **First larger value anywhere.** Ask: "Must the larger value come after this one in nums2?" Let them run `greater-to-the-left`.
- **Taking off only one value.** Ask: "What if the new value is larger than the top two waiting values?" Let them run `stacked-pops`.
- **No larger value at all.** Ask who is still on the stack at the end, and what the map says about them. Let them run `decreasing-run`.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many values can come off the stack in the whole run.

## Prerequisites

- Using a stack: push, pop and look at the top.
- A map from a value to its answer, with a default for a missing key.
