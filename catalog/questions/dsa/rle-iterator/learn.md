## Pattern

A stream of runs read in order, where each call moves a cursor forward by a count and the cursor only ever moves forward.

## Key insight

A call does not need to see each element it passes. It only needs to know how many elements the current run still holds. A run that is used up whole is passed over in one step, and the cursor never goes back.

## Questions that lead there

1. How many steps does one call take if it walks the sequence element by element? What if n is a billion?
2. What does the call really need to know about the current pair?
3. If the request is bigger than what the pair holds, what can you do with the whole pair?
4. When the request fits, which value does the call return, and which pair is it in?
5. What does that mean for the pairs across all calls?

## Traps

- **Moving on when the request exactly fits a pair.** The call still ends on that pair. Let them run `trap-exact-run-end`.
- **Returning the value where the call starts.** The answer is the value where it ends. Let them run `trap-first-value`.
- **Giving up at the first pair.** A call that runs past its pair must carry on into the next ones. Let them run `trap-crosses-runs`.
- **Pairs with a count of zero.** They hold nothing and should be passed over without an answer. Ask what `zeros-between` tests.

## Prerequisites

- Reading an array in pairs.
- Keeping state between calls on a class (a cursor and a remainder).
- Amortised cost: why a pointer that only moves forward gives O(1) per call on average.
