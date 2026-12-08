## Pattern

Count how often each value appears, then clear the cheapest values first.

## Key insight

A value disappears only when every one of its copies is removed, and that costs exactly its count. So the best use of the removals is to clear values in order of their counts, smallest first. Each cleared value takes one away from the answer. The first value you cannot afford ends the job, because every later value costs at least as much.

## Questions that lead there

1. If you remove one element, does any value disappear? When does one disappear?
2. What does it cost, in removals, to make one particular value vanish completely?
3. If you have to pick which value to wipe out, which one is the cheapest?
4. After you clear the cheapest value, what changes for the next choice?
5. Can clearing a value partway through help you count fewer distinct values?
6. When should you stop, and why does the first value you cannot afford decide that?

## Traps

- **Counting each removal as one value gone.** Ask: "Does one removal make a value vanish if that value still has copies?" Let them run `one-per-removal-trap`.
- **Clearing the most common value first.** Ask: "How many removals does the most common value cost compared with the rarest one?" Let them run `most-frequent-trap`.
- **Missing the exact fit.** Ask: "If a value has exactly as many copies as removals left, can you still clear it?" Let them run `exact-fit-trap`.

## Prerequisites

- Counting how often each value appears.
- Sorting a list of numbers.
