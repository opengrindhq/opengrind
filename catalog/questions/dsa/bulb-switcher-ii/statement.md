A room has `n` bulbs, labelled from `1` to `n`. All of them are on at the start. There are four buttons, and each one flips a set of bulbs. A flip turns an on bulb off, and an off bulb on.

- Button 1 flips every bulb.
- Button 2 flips the bulbs with even labels.
- Button 3 flips the bulbs with odd labels.
- Button 4 flips the bulbs whose labels are one more than a multiple of 3: 1, 4, 7 and so on.

<figure data-figure="question"></figure>

You must press exactly `presses` times in total. Each press can be any button, and you may press the same button again.

Return how many different on-off patterns the bulbs can be in after the last press. If `presses` is 0, the bulbs stay as they are, and that is one pattern.

## Constraints

- `1 <= n <= 1000`
- `0 <= presses <= 1000`
