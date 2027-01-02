## Pattern

Dynamic programming over prefixes: cut a list into exactly k blocks, one block at a time, trying every start for the newest block.

## Key insight

Once you fix where the newest part starts, its score is known and the values before it are a smaller copy of the same question. The best total for those, with one part fewer, is already worked out.

## Questions that lead there

1. Show `question`. When does a repeated value count twice, and when is it lost?
2. How would you find the best split with no cleverness at all? Show `every-split`, then step through it.
3. Two boxes turned orange. What do they have in common, and did the earlier cuts matter to them?
4. About how many splits are there for a hundred values in fifty parts?
5. Every split needs scores of blocks. If you know the score of a block, what does one more value change? Show `block-scores`, then step through it.
6. Look at the last part of the best split. If you knew where it starts, what else would you need to know?
7. So what should a box hold, and which row does it read? Show `one-part-more`, then step through it.
8. Why do some boxes hold -1?
9. How would you get the parts themselves back, not only the total?

## Traps

- **Cutting at the first repeat.** Ask: "You have one cut. How many repeats does each place for it separate?" Let them run `first-repeat-trap`.
- **Cutting into equal lengths.** Ask whether length has anything to do with the score. Let them run `even-split-trap`.
- **Changing one row in place.** Ask which number of parts the box being read belongs to. Let them run `whole-row`: with one part allowed, the total comes out too high.
- **Ending the newest part one value too late.** Ask which values the box being filled covers. Let them run `rising`: the total is more than the number of values.

## Prerequisites

- Counting different values with a set.
- Recursion, and saving an answer so it isn't worked out twice.
