## Pattern

Backtracking: decide one request at a time, carry the balances along, and undo each choice on the way back.

## Key insight

One request changes only two balances. So move from one set to the next by undoing and granting a few requests, and keep a count of the buildings that are not at zero.

## Questions that lead there

1. Show `question`. If you grant only the request from 0 to 1, what is wrong with buildings 0 and 1?
2. Which request repairs both? What does that say about judging one request alone?
3. What single number per building tells you whether a set is allowed?
4. Each request is granted or skipped. How many sets do three requests make? And 16?
5. Show `every-set`, then step through it. Which rows have no red, and which of them gives the answer?
6. Compare the rows for two sets that differ by one request. How many balances can differ?
7. So how could you get from one set to the next without starting from zeros?
8. Show `grant-and-undo`, then step through it. What is undone before 1 → 2 is skipped?
9. After 0 → 1 alone, two buildings are not at zero. Why is it wrong to stop there?
10. With 20 buildings, how can you tell that all of them are at zero without looking at each?
11. What does a request from a building to itself do to the balances, and to the count of granted requests?

## Traps

- **Dropping requests that stay put.** Ask: "It changes no balance, but is it granted?" Let them run `stay-and-swap`.
- **Stopping as soon as a building is not at zero.** Ask what a later request could still do. Let them run `example-1`.
- **Looking only for swaps.** Matching each request with its reverse misses a loop through three buildings. Let them run `loop-with-extra`.
- **Forgetting to undo.** Ask what the balances hold when the next set begins. Let them run `swap-and-one-way`.
- **Treating equal requests as one.** Two copies are two employees. Let them run `doubled-pairs`.

## Prerequisites

- Recursion, with two calls inside one call.
- Reading and changing a list of counts by position.
