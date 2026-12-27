## Pattern

A table of slots where a key's remainder picks its starting slot, and a taken slot sends the key on to the next one, round the table.

## Key insight

There are as many slots as keys, so every arriving key has at least one empty slot left. One trip round the table visits every slot, so the walk always finds it.

## Questions that lead there

1. Show `question`. With 4 slots, where does the key 7 start? And the key 3?
2. Both want the same slot. What should the second key do?
3. What if the taken slot is the last one? Show `stop-at-end`, then step through it.
4. At the end, which key is missing, and which slot is empty?
5. When a key arrives, how many slots can the keys before it have filled at most?
6. So what is always true about the table at that moment?
7. How do you make sure the search reaches that empty slot? Show `walk`, then step through it.
8. How do you write "the next slot" so that the last one leads to slot 0?
9. Which value can mark an empty slot, if a key can be 0?
10. Which keys would make this slowest? Show `crowd`, then step through it.

## Traps

- **Stopping at the last slot.** The key is dropped although an earlier slot is empty. Let them run `wrap-needed`: the second 1 has nowhere to go.
- **Using 0 as the empty mark.** A stored 0 then looks like a free slot, and the next key overwrites it. Let them run `multiples-up`.
- **Dividing instead of taking the remainder.** Ask for the quotient and the remainder of 5 divided by 3. Let them run `example-2`: the quotient picks the wrong slot for the first key.
- **Skipping a key that is already stored.** A repeated key needs a slot each time. Let them run `same-key-thrice`: the two other slots stay empty.

## Prerequisites

- Arrays, and reading or writing one position.
- The remainder of a division.
- A loop inside a loop.
