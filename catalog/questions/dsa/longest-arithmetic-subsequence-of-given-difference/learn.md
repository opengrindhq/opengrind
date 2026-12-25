## Pattern

Dynamic programming with a hash map. Each value remembers the longest chain that ends at it.

## Key insight

Only one value can come just before a number: that number minus the difference. So the longest chain ending at the number is one longer than the longest chain ending at that value so far.

## Questions that lead there

1. Show `question`. If a chain ends at 8 here, which value must come just before the 8?
2. Must that value sit right next to the 8, or only somewhere before it?
3. How would you find the longest chain ending at each number with no cleverness at all? Show `every-earlier`, then step through it.
4. In the last step, two lengths are green. Which one do you extend, and why?
5. How many comparisons is that for 100,000 numbers? How many of them find something?
6. You know exactly which value you are looking for. What could you remember so you never have to search?
7. Show `one-lookup`, then step through it. Which entry does each number read, and which does it write?
8. At the second 7, the entry goes from 1 to 3. Why is it safe to forget the 1?
9. With difference 0, which entry does a number read? Show `zero-difference`, then step through it. What goes wrong if you write first?

## Traps

- **Neighbours only.** Ask whether the numbers of a chain have to sit side by side. Let them run `subarray-trap`.
- **Sorting first.** Ask whether a sorted list still has the order the chain must follow. Let them run `order-trap`.
- **Keeping the first length found for a value.** A later copy may end a longer chain. Let them run `example-4`.
- **Writing before reading.** With difference 0 a number then finds itself. Let them run `zero-step-run`.
- **Adding the difference instead of taking it away.** Ask what comes before the number, not after it. Let them run `example-1`.
- **Counting a lone number as 0.** A number with nothing before it is still a chain of 1. Let them run `single-element`.

## Prerequisites

- What a subsequence is, and how it differs from a run of neighbours.
- A hash map with a number as its key.
