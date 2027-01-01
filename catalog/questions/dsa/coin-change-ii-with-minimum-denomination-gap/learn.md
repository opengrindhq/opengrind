## Pattern

Counting combinations by their largest coin, over sorted denominations, with a prefix table that says how many ways the first few coins have.

## Key insight

Every combination has exactly one largest coin. Once that coin is fixed, the other denominations allowed are the first few sorted coins, and an earlier row already counts them.

## Questions that lead there

1. Show `question`. Write out the combinations for this target. Which one breaks the gap rule?
2. How could you build each combination only once? What if the largest coin always comes first?
3. Show `build` and step through it. When a new coin is paid, why is it enough to compare it with the coin just before it?
4. What do all the combinations in one top branch have in common? Can a combination be in two branches?
5. Fix the largest coin and pay one of it. What are the two ways to pay what is left?
6. In the sorted list, where are the coins that may join it?
7. So what should one row of counts hold, to be ready for any later coin?
8. Show `largest` and step through it. What do the blue and orange boxes stand for? Why is a row crossed out?
9. When the largest coin is 3, which row is read, and which one is skipped?
10. Why can't we keep only the newest row?

## Traps

- **Ignoring the gap.** Plain coin change counts too many. Let them run `close-pair-trap`.
- **Dropping only the next smaller coin.** Ask how many smaller coins can be too close. Let them run `gap-too-wide`.
- **Asking for more than the gap.** A difference of exactly the gap is allowed. Let them run `three-coins-gap-two`.
- **Paying the largest coin only once.** Ask where two 2s are counted. Let them run `one-coin-exact`.
- **Forgetting to sort.** Then the allowed coins aren't the first few. Let them run `gap-one-plain`.

## Prerequisites

- Counting coin combinations without a gap rule.
- Reading an earlier row of a table to fill a later one.
