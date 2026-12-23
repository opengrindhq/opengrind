## Pattern

Long division, with a hash map that remembers each leftover and where it first appeared.

## Key insight

The next digit depends only on the amount left over. So when a leftover comes back, the digits since its first place repeat forever.

## Questions that lead there

1. Show `question`. What do the parentheses say about the 3?
2. Work out 7 ÷ 12 by hand. What is the whole part, and what is left over?
3. How do you get the first digit after the point from that leftover?
4. What decides the digit after that? Does it depend on the digits before it?
5. So what happens if a leftover comes back? Show `scan`, then step through it on 22 ÷ 7.
6. What if nothing is left over? Show `ends`.
7. How much longer does each scan get? What is that for an answer of 10,000 digits?
8. What would you store so that one lookup says where a leftover first appeared?
9. Show `lookup`, then step through it. Where does the parenthesis open, and why not earlier?
10. Can the division go on forever without a leftover coming back? How many different leftovers are there?
11. Is a digit that comes twice in a row enough to stop? Show `equal-digits`.

## Traps

- **Comparing digits.** Show the picture of equal digits. Ask what differs between its two columns. Then let them run `one-three-hundredth` and `one-sixth`.
- **Signs.** Ask which inputs make the answer negative. Let them run `negative-denominator` and `both-negative`.
- **Parenthesis one place late.** Ask whether the position is saved before or after the digit is added. Let them run `five-sixty-sixths`.
- **The smallest integer.** Ask what its absolute value is, and whether 32 bits can hold it. Let them run `min-int-by-minus-one`.

## Prerequisites

- Whole-number division and its remainder.
- Hash maps: finding a value by its key in about one step.
- The range of a 32-bit integer.
