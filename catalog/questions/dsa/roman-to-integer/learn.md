## Pattern

One pass over a string, where a look at the next letter decides what this letter means.

## Key insight

A letter is taken away exactly when the next letter is larger. One look ahead settles it, and all six pairs follow the same rule.

## Questions that lead there

1. Show `question`. What would you get if you added every letter of XIV? What should it be?
2. Try adding every letter of XLII. Show `add-all`, then step through it. At which letter does the total go wrong?
3. The total ends 20 too high, and X is only worth 10. Why 20?
4. Look at the six pairs. In each one, which letter comes first, the smaller or the larger?
5. In a valid numeral, can a smaller letter stand right before a larger one anywhere else?
6. So what do you need to look at to settle one letter?
7. Take 10 away at the X, then add 50 at the L. What is the pair worth now? Did it need special code?
8. Show `look-ahead`, then step through it. Ask what each letter counts as before the step shows it.
9. What happens at two equal letters? What happens at the last letter, which has nothing after it?

## Traps

- **Adding every letter.** Ask what XLII should mean and what the total gives. Let them run `xlii-forty`.
- **Taking away only I.** Ask whether the rule depends on which letter comes first. Let them run `cxc-tens`.
- **Taking away the larger letter.** Ask which letter of IX is taken from which. Let them run `ix-at-end`.
- **Taking away an equal letter.** Ask what `<=` does to the first I of II. Let them run `xlii-forty`.
- **Reading past the end.** Ask what the code compares the last letter with. Let them run `single-letter`.

## Prerequisites

- Strings, and reading one letter by letter.
- A map from a letter to its value.
