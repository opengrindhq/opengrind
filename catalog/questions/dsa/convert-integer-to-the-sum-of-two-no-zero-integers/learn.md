## Pattern

Try candidates in a fixed order and stop at the first one that passes.

## Key insight

The only rule is that no digit is zero. A split fails only when one of its two parts contains a zero, so a fixed split often fails, but a search over the splits finds one that works.

## Questions that lead there

1. For a given n, how many splits are there, and what makes one split valid?
2. Take n = 101. Does 1 and 100 pass? Which part breaks the rule?
3. Could a different split of the same number avoid the zero?
4. What does it cost to check one split, and to check all of them, when n is at most 10,000?
5. What should you do when a split fails?

## Traps

- **One fixed split.** Ask: "What happens when the second part has a zero?" Let them run `one-zero-tail`.
- **Looking only at the last digit.** Ask: "Can a zero hide inside the number, not at its end?" Let them run `middle-zero`.
- **Halving.** Ask: "Do both halves of 20 avoid zero?" Let them run `halves-trap`.

## Prerequisites

- Decimal digits, and reading a number as text.
- Trying candidates in order.
