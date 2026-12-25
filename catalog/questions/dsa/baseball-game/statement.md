You keep a record of scores. It starts empty. You get a list `operations`, and you apply its entries from first to last:

- An integer `x`, written as a string, adds the score `x`. It may be negative.
- `+` adds a score equal to the sum of the two most recent scores.
- `D` adds a score equal to twice the most recent score.
- `C` deletes the most recent score.

A deleted score is no longer on the record, so later entries never count it.

<figure data-figure="question"></figure>

Return the total of the scores that remain. If none remain, return 0.

Every entry is valid: `+` always finds two scores on the record, and `D` and `C` always find one. Every score and the total fit in a 32-bit signed integer.

## Constraints

- `1 <= operations.length <= 1000`
- Each entry is `"C"`, `"D"`, `"+"`, or an integer from `-30000` to `30000` written as a string.
