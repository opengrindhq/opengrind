## Pattern

One walk along the list in two parts: climb while the values rise, then descend while they fall, and check where the walk ends.

## Key insight

The first place the climb stops is the only possible peak. Every position before it has a higher value next, and a later peak would need the climb to go on. So one check of the fall after it decides the answer.

## Questions that lead there

1. Show `question`. What makes this list a mountain? Which positions can never be the peak?
2. How would you check it with no cleverness at all? What gets read again and again?
3. Show `one-mountain`. You stand on the first value and the next one is higher. Can the first value be the peak?
4. Step until the climb stops. Could a later position still be the peak? What would the step in front of you have to do?
5. What must be true of the place where the climb stopped, before you go on?
6. Step through the fall. Where must it end for the answer to be `true`?
7. Show `second-climb`. Before each step, ask what the walk will do. Why doesn't it climb again?
8. What should the walk do when the next value is equal? Show `level-step`, a walk with a mistake, and step through it. Where should it have stopped?

## Traps

- **Trusting the highest value.** Ask: "Does knowing where the highest value sits tell you how the values beside it behave?" Let them run `zigzag-trap`.
- **Allowing equal values on a slope.** Ask: "Is a step from 3 to 3 a rise, a fall, or neither?" Let them run `plateau-top`.
- **Not checking that there is a fall.** Ask what the walk does when the list only rises. Let them run `strictly-rising`.
- **Not checking that there is a climb.** Ask where the climb stops when the list only falls. Let them run `strictly-falling`.

## Prerequisites

- Walking a list with an index, without reading past its end.
- Comparing each value with the next one.
