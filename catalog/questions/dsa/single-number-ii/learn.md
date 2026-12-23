## Pattern

Count the ones in each bit position, and keep each count modulo three. Whatever comes in threes disappears from the remainder.

## Key insight

Three copies of a value have the same bit in every position, so together they add 3 or 0 to that position's count. The remainder after dividing by 3 is the lone value's own bit.

## Questions that lead there

1. Show `question`. How would you find the lone value if memory were free?
2. Show `map-counts`, then step through it. How many entries does the map hold at the end, and how many on a list of 30,000 values?
3. If values came in pairs, exclusive-or would cancel them. What does the third copy of a value do? Show `xor-leftover`, then step through it.
4. Each bit of `result` is a tiny counter. What does it count up to before it starts again, and what do we need instead?
5. Show `count-columns` with only the list. Look down one column. How much can a triple add to its count?
6. What is left of that count after dividing by 3? Now step through the ones place.
7. In the fours place there are two whole triples. Why is the remainder still 0?
8. Step to the end. How do the remainders give the answer?
9. How many positions must the loop cover, and what is special about the top one?

## Traps

- **Reusing the pairs trick.** Ask what exclusive-or does with the third copy of a value. Let them run `xor-trap`.
- **Adding to a set and removing on the next visit.** Ask where a value is after its third visit. Let them run `set-trap`.
- **Forgetting the sign.** Ask what bit 31 means for a negative number, and what Python makes of it. Let them run `negative-triple`.
- **Stopping before bit 31.** Ask which bits the smallest 32-bit integer has. Let them run `smallest-value-single`.

## Prerequisites

- Numbers in binary, and reading one bit with a shift and `& 1`.
- Remainders after dividing.
- What exclusive-or does to a bit. The pairs version of this question is a good warm-up.
