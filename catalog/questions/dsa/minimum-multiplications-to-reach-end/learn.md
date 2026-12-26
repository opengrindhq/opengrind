## Pattern

Breadth-first search over values: each number in the list is one step from a value to another.

## Key insight

What you can do next depends only on the value you hold. So explore each value once, in rounds of one more step. The first round that holds the end gives the fewest steps, and a number that repeats in the list adds nothing.

## Questions that lead there

1. Show `question`. From the start value, which values can one step reach?
2. Could you just keep multiplying until you pass the end, or divide back from it? What does the remainder do to that plan?
3. Show `rounds`, then step to round 2. Two routes meet at 6. Do we need to follow both?
4. Step to round 4. How do we know no route with fewer steps reaches 36?
5. How many different values can there ever be? Show `runs-out`, then step through it. How does the search know it is finished?
6. Which part of the product does one step keep? Show `five-digits`, then step through it.
7. The list holds the same number three times. Show `repeats`, then step through it. Which tries never find anything new?
8. When does dropping the repeats save nothing?

## Traps

- **Taking the wrong remainder.** Ask what 11 times 9001 gives, and which digits the statement says to keep. Let them run `wrap-around`.
- **Looking for a step when none is needed.** Ask what the answer is when the start already equals the end. Let them run `same-start-end`.
- **Dropping values above the end.** Ask whether a value can get smaller after a step. Let them run `big-start-small-end`.
- **Following one route all the way down.** The first route found may not be the one with the fewest steps. Let them run `example-2`.
- **Never finishing.** Ask what happens when every step gives a value reached before. Let them run `lost-in-cycle`.

## Prerequisites

- Breadth-first search with a queue, and marking what was already reached.
- Why the first arrival at a value has the fewest steps when we go round by round.
- What a remainder is, and why it keeps values in a fixed range.
