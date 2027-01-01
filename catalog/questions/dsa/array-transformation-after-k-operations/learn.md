## Pattern

Simulate a few rounds by hand, find the cycle, then jump straight to the answer.

## Key insight

After the first round, the largest value never changes again. Two rounds with the same largest cancel, so from then on only two lists take turns.

## Questions that lead there

1. Show `question`. What does the list become after this one round?
2. Show `every-round` at its start. Each pile is a value, and the blue part will be its gap up to the largest. What does the largest value itself become?
3. Step to the first round. Which value is the largest now, and where did it come from?
4. Step to the second round. The order is back. Is the list back too? What has changed?
5. The list holds a 0 again. What will that 0 become in the next round, and what will the largest be after it?
6. Step through the last two rounds. What do the orange and blue parts of each pile do? Work out `L - (L - x)`.
7. How much work is a billion rounds on 10,000 values? How many different lists can turn up after the first round?
8. So if K is odd, which rounds are left after the others cancel? Show `odd-rounds`, then step through it.
9. If K is even and at least 2, which two rounds are left? What do they do to `x` together? Show `even-rounds`, then step through it.
10. And when K is 0?

## Traps

- **Thinking an even K brings the list back.** Ask whether the first two rounds use the same largest value. Let them run `two-ops-small`.
- **Forgetting that 0 is even.** Ask what should come back when no round runs. Let them run `no-ops-repeats`.
- **Keeping the first largest value for every round.** Ask what the largest is after one round. Let them run `mixed-four-rounds`.
- **Thinking the list settles after two rounds.** Let them run `mixed-three-rounds`.
- **Changing values in place while still looking up the largest.** The 7 is gone before the later values use it. Ask what "the same largest for all" needs, and let them run `mixed-three-rounds`.

## Prerequisites

- Finding the largest and smallest value of a list in one pass.
- Simple algebra with brackets, such as `a - (a - x)`.
- Telling odd from even with a remainder.
