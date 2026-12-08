A room has `n` bulbs, labelled from `1` to `n`. All of them are on at the start. The wall has four buttons, and each button flips a set of bulbs:

- Button 1 flips every bulb.
- Button 2 flips the bulbs with even labels.
- Button 3 flips the bulbs with odd labels.
- Button 4 flips the bulbs whose labels are one more than a multiple of 3: 1, 4, 7, and so on.

You must press buttons exactly `presses` times in total, choosing any button on each press. Return how many different on-off patterns the bulbs can end in.

## Constraints

- `1 <= n <= 1000`
- `0 <= presses <= 1000`
