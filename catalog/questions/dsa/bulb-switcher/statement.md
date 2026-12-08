There are `n` bulbs in a row, numbered 1 to `n`. All of them start off.

Work through `n` rounds. In round `i`, flip every bulb whose number is a multiple of `i`: a bulb that is off turns on, and a bulb that is on turns off. Round 1 flips every bulb, round 2 flips every second bulb, and so on, until round `n` flips only bulb `n`.

Return how many bulbs are on after round `n`. If `n` is 0 there are no bulbs, so the answer is 0.

## Constraints

- `0 <= n <= 10^9`
