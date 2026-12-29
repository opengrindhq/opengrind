## Pattern

Greedy, in one walk: let each group grow while its product is at most `k`, and start a new group only when it must. Check for a zero first.

## Key insight

Slide any cut to the right until the next number would take the product past `k`. The group before it still fits, and the group after it only loses numbers, so its product can't grow. Waiting never adds a group. This needs every number to be at least 1, so a zero is handled on its own.

## Questions that lead there

1. Show `question`. After all the moves, what is each number that remains made of?
2. So what are we really choosing, if the order of the moves doesn't matter?
3. When can a stretch of neighbours become one number? What about a number that is already above the limit?
4. If you knew the shortest length for every shorter start of the row, how would you get the next one? Show `every-cut`, then step through it.
5. How many groups does that check for 100,000 numbers?
6. Look at the green last groups. What do they have in common?
7. Show `slide` with the plan that cuts early. What happens to each product if the first cut moves one number right? Then show the cuts moved.
8. Could moving a cut to the right ever add a group?
9. So when must a group end? What do you need to remember to notice that moment? Show `walk`, then step through it.
10. The walk trusts that a product never shrinks. Which number breaks that? Show `zero`, then step through it.

## Traps

- **Treating a zero like any other number.** Ask what the zero can do to the 9 beside it, and then to the next one. Let them run `zero-after-blocker`.
- **Restarting the product at 1.** Ask which group the number that didn't fit belongs to. Let them run `example-1`.
- **Refusing a product that equals the limit.** Ask what "at most" allows. Let them run `rising-to-limit`.
- **Holding the product in a 32-bit integer,** in C++ or Java. Ask how big it can get before the comparison. Let them run `repeated-max`.

## Prerequisites

- Walking an array once while remembering a little.
- Knowing that multiplying by a number that is at least 1 never makes a product smaller.
