## Pattern

Simulation in rounds: count adjacent pairs in a hash map, choose one by a clear rule, rewrite the list, and repeat until the rule says stop.

## Key insight

Each join changes the list, so it changes the pairs. Count again on the new list every round. Counting may overlap, but joining may not, so the two passes move differently.

## Questions that lead there

1. Show `question`. What are the starting ids of `a`, `b` and `c`?
2. Which pairs of neighbours does `abcabc` hold, and how often does each occur?
3. Two pairs tie. Which one does the statement choose, and what must you remember to know that?
4. Join it by hand. What does the list look like now, and which pairs does it hold?
5. Could you have known about those pairs before the first join? Show `rounds`, then step through it.
6. Now take `aaab`. How many times does the pair `a`, `a` occur? Show `count-pairs`, then step through it.
7. The count is two. How many times can you really join that pair in `aaab`? Show `join-pairs`, then step through it.
8. How far does the counting pass move each time, and how far does the joining pass move?
9. Does it matter which of two tied pairs goes first, if both get joined in the end? Show `tie-by-letters`, then step through it.
10. How many rounds can there be, at most? What does each one cost?

## Traps

- **Skipping past a pair while counting.** Ask how many pairs start inside three equal letters. A counter that jumps two places finds one, and never joins anything. Let them run `example-1`.
- **Moving one place after a join.** The second token of the pair gets used twice. Ask which tokens are used up after a join. Let them run `all-same-run`.
- **Breaking a tie by the alphabet.** The ids come out swapped. Ask what decides which pair gets the smaller id. Let them run `tie-order-trap`.
- **Counting only once.** Joining the pairs of the starting list never finds a pair made from a joined token. Let them run `nested-merges`.
- **Stopping when the count equals the threshold.** Ask what "below the threshold" says about an equal count. Let them run `example-2`.
- **No pairs left.** With threshold 1 the list can shrink to one token. Ask what the highest count of an empty map is. Let them run `pair-distinct`.

## Prerequisites

- Hash maps for counting.
- Walking a list with an index that sometimes moves by two.
