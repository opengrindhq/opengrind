## Pattern

Search over a range of possible answers, and count how many candidates fall at or below each guess.

## Key insight

The number of fractions at most a value `x` only grows as `x` grows. So you don't need the sorted list. Bisect on `x` until the count reaches `k`, and the largest fraction that qualifies is the answer.

## Questions that lead there

1. How many fractions are there for 1,000 values? How many would you have to sort?
2. If you guess a value `x`, how many fractions are at most `x`? Does that number go up or down as `x` grows?
3. For one numerator, which denominator gives the fraction closest to `x` from below?
4. When one numerator's pointer moves right, what happens to the next numerator's pointer?
5. Once the count reaches `k`, which fraction should you report?

## Traps

- **Only numerator 1.** Ask: "Which fraction is the largest in this list, and what is its numerator?" Let them run `numerator-two-wins`.
- **Zero-based k.** Ask: "Is the first fraction at position 0 or position 1?" Let them run `first-smallest`.

## Prerequisites

- Binary search on a sorted range of values.
- Two pointers that move in one direction.
- Comparing fractions by cross-multiplying, so the numbers stay exact.
