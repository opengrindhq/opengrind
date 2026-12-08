## Pattern

Store only what matters for a repeated question, and keep enough information to answer it later.

## Key insight

A zero in one vector makes its product zero, so it can be left out. What must be kept is each nonzero value together with its position, because the position decides which entry of the other vector it meets.

## Questions that lead there

1. If one vector has zeros in most places, which products are always zero?
2. Which positions does the answer really depend on?
3. What must you remember about each nonzero value so it meets the right entry later?
4. Does the other vector also need to be stored in this way?

## Traps

- **Pairing by rank.** Ask which positions the two nonzero lists share. Let them run `rank-trap`.
- **Second nonzero list.** Ask what happens when the other vector is zero at a stored position. Let them run `rank-trap-two`.

## Prerequisites

- Lists and indexing.
- Writing a class with a constructor and a method.
