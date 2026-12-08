## Pattern

Reading a value from symbols where the order of the symbols changes what they mean.

## Key insight

A symbol is taken away only when the symbol after it is bigger. Checking one step ahead is enough, so the whole rule fits in one pass.

## Questions that lead there

1. If you added every letter in XLII, what would you get? Is that the right number?
2. In a pair like XL, which letter is the bigger one, and where does it sit?
3. When should a letter be added, and when should it be taken away?
4. What do you need to look at to decide that for one letter?
5. What happens at the last letter, which has nothing after it?

## Traps

- **Adding every letter.** Ask what XLII should mean and what your total gives. Let them run `xlii-forty`.
- **Applying subtraction only to I.** Ask whether the rule depends on which letter comes first. Let them run `cxc-tens`.
- **Looking the wrong way.** Ask whether the bigger letter is before or after the smaller one in a pair like IV. Let them run `ix-at-end`.

## Prerequisites

- Strings and reading a string letter by letter.
- A map from a letter to a value.
