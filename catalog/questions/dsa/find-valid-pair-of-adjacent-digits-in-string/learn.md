## Pattern

Count first, then scan: one pass over the whole string gathers the counts, and a second pass uses them to choose.

## Key insight

A digit's count depends on the whole string, not on the pair it sits in. Count every digit once, and each pair needs only two lookups.

## Questions that lead there

1. Show `question`. Which digits here appear exactly as many times as their value?
2. Can you judge the first pair by looking at its two digits alone? What else do you need to read?
3. How would you do it with no cleverness at all? Show `count-again`, then step through it.
4. Compare the first two pairs in that run. What did we work out twice?
5. Does a digit's count change from one pair to the next? So when should we count?
6. How many different digits are there? How much space do the counts take?
7. Show `count-then-look`, then step through the first pass. Why can't we choose a pair while still counting?
8. Step through the second pass. What three things do we check for each pair, and why do we stop at the first that passes?
9. Show `none-valid`. Which check rejects its first pair, and what do we return at the end?

## Traps

- **Forgetting that the digits must differ.** Ask what happens when a digit that fits sits next to its copy. Let them run `equal-pair-trap`, which then returns the pair 22.
- **Choosing while still counting.** Ask: "How many 3s have you read when you judge the first pair?" Let them run `example-1`, which then returns an empty string.
- **Counting only inside the pair.** Ask how often a 3 can appear in two characters. Let them run `short-valid`, which then returns an empty string.

## Prerequisites

- Looping over a string, and over its neighbouring characters.
- A list used as counters, where the position is the digit being counted.
