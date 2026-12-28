## Pattern

A greedy scan from left to right, with a difference array that remembers where each group of blocks stops.

## Key insight

Once everything to the left is settled, only blocks starting at a position can still lower it. So the number that start there is forced: what `nums` asks for, minus what earlier blocks already take. That earlier amount changes only where blocks start or stop, so one carried count is enough.

## Questions that lead there

1. Show `question`. Which blocks can lower the element at position 0?
2. So how many times must we use that block? Do we have a choice?
3. Position 0 is settled. Which blocks can we still use to lower position 1?
4. Show `columns-add-up`, then step through it. Before each step, add up the blocks already written in the next column and say how many more must start there.
5. What if the blocks already over a position take more than it holds? Show `too-many`, then step through it.
6. What if the last element still needs lowering? Show `no-room`, then step through it.
7. Could a different set of moves work where this one gets stuck?
8. How much work is it to lower `k` elements for every start? What if `k` is 50,000?
9. Moving one position right, which blocks can start or stop being over us?
10. What is the least we need to write down so we know when blocks stop? Show `carry-count`, then step through it.

## Traps

- **Refusing the last block that fits.** When i + k equals n, the block ends exactly on the last element. Let them run `touches-end`.
- **Skipping an element with no room for a block.** Ask what is left on that element. Let them run `stuck-repeats`.
- **Never stopping a block.** Ask how far a block reaches. Let them run `block-then-zero`.
- **Ignoring an element that is lowered too far.** Ask whether any move raises an element again. Let them run `middle-too-high`.
- **Checking only that the sum divides by k.** That is needed, but it says nothing about where the numbers are. Let them run `wide-gap`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a running total while scanning.
