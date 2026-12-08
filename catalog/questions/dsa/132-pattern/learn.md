## Pattern

A scan from one end that keeps a short list of candidates, so each value is handled a fixed number of times.

## Key insight

Walk from right to left. When a bigger value arrives, every smaller value it passes can serve as the middle value of a pattern, and only the largest of those matters. A value further left that is below that largest candidate completes the pattern.

## Questions that lead there

1. Write the three nested loops. How many triples is that for 200,000 values?
2. Fix the high value. Which value on its left is the best low value, and why?
3. Which values to the right of the high value could be the middle value?
4. If you scan from the right, what does a bigger value on the left do to the values you have already seen?
5. Of the values it passes, which one is the most useful for the checks that come later?
6. How could you store those candidates so that the ones no longer useful are dropped?

## Traps

- **Using the smallest value anywhere.** Ask: "Must the low value come before the high one?" Let them run `min-after-trap`.
- **Taking the largest value as the high one.** Ask whether the high value has to be the biggest in the list. Let them run `max-middle-trap`.
- **Keeping the smallest popped value.** Ask which of the passed values is best to keep. Let them run `two-middles`.
- **Equal values.** Ask whether a value equal to another can sit strictly between them. Let them run `all-equal` and `equal-low-trap`.

## Prerequisites

- Nested loops, and counting how many triples a list of a given size has.
- Stacks: pushing, popping and reading the top.
