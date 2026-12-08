## Pattern

Walk the pillow forward and back, then notice that the walk repeats, so you only need the position inside one repeat.

## Key insight

The pillow's walk is a path that goes up to person `n` and back down to person `1`. That takes `2 * (n - 1)` seconds, and then it starts over. So the time can be reduced to the part inside one cycle. Inside a cycle, the holder is at distance `t` from the start if `t` is at most `n - 1`, and otherwise on the way back.

## Questions that lead there

1. How many seconds does it take the pillow to go from person 1 to person n?
2. How many seconds does the whole trip there and back take?
3. After one full trip, where is the pillow?
4. If the time is larger than one trip, which part of the trip is it in?
5. Once you know how far into the trip the time falls, how do you turn that into a person's number?

## Traps

- **Ignoring the turn at the end.** Ask: "What happens when the pillow reaches person n?" Let them run `turn-back-trap`.
- **Using the wrong trip length.** Ask: "Does the walk take the same time back as forward? Count the steps." Let them run `period-trap`.
- **Forgetting the short cases.** Ask: "What if time is smaller than the trip to the end?" Let them run `long-line-one-second`.

## Prerequisites

- Remainders and cycles.
- Following a position through a few steps by hand.
