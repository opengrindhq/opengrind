## Pattern

One pass over the list, looking up each pair's sum among the sums already seen.

## Key insight

A pair matters only if its sum came up before. If you can ask "have I seen this sum?" in constant time, one pass is enough.

## Questions that lead there

1. Show `question`. Which pairs are in this list, and what does each one add up to?
2. How many pairs does a list of `n` values have?
3. How would you find a match with no cleverness at all? Show `every-pair`, then step through it.
4. How many cells of the grid does one check settle?
5. Take the pair 2, 5, which makes 7. What do you need to know about the pairs before it?
6. What could you keep as you walk, so you don't have to scan back?
7. Show `seen-sums`, then step through it. When a lookup finds nothing, which checks does it rule out?
8. Should a sum join the set before or after its own lookup? What happens with only two values in the list?
9. When can you stop early, and when must you read the whole list?

## Traps

- **Comparing only sums next to each other.** Ask: "Do the two matching pairs have to sit side by side?" Let them run `trap-far-apart`.
- **Skipping pairs that share a value.** Ask: "Do these two pairs start at different positions?" Let them run `neighbours-match`.
- **Adding before looking up.** Ask: "What will the very first sum find in the set?" Let them run `two-values-apart`.

## Prerequisites

- Lists and a single pass over them.
- What a set is, and what a lookup in one costs.
