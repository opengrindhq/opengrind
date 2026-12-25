## Pattern

Undo one step of a running XOR. Each element comes from two neighbouring prefixes.

## Key insight

The prefix before position i is the XOR of every element before it. The prefix at i holds the same elements and one more. XOR the two: everything shared appears twice and cancels, and only the new element is left.

## Questions that lead there

1. Show `question`. Which element of arr can you read straight off pref, and why?
2. Suppose you know the first few elements. How would you find the next one? Show `rebuild`, then step through it.
3. How many XORs is that for 100,000 values?
4. Look down the `running` column of `rebuild`. Where have you seen those numbers before?
5. What is a value XORed with itself? What is a value XORed with 0?
6. Show `shared-part`. Which elements are in both of two neighbouring rows? Step through it and say what is left.
7. Show `in-binary`. When one more element is XORed in, which digits change? What does that say about the element?
8. Why does the first element need a line of its own?

## Traps

- **Using the same formula at position 0.** Ask which prefix comes before the first one. Let them run `wrap-trap`: the first element comes out wrong.
- **Subtracting instead of using XOR.** Ask what subtraction undoes. Let them run `two-elements`: the second element comes out negative.
- **Using the element before instead of the prefix before.** Ask which elements the earlier prefix holds. Let them run `wrap-trap`: the third element comes out wrong.

## Prerequisites

- Bitwise XOR, and reading a small number in binary.
- Running totals, where each value covers everything from the start.
