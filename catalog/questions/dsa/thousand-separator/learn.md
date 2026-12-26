## Pattern

Build a text in one pass, and decide each separator from how many characters remain to the end.

## Key insight

The groups are fixed from the right. So after the first digit, a group starts at a digit exactly when the digits from it to the end split into threes with none over. A dot goes there.

## Questions that lead there

1. Show `question`. Which groups must have exactly three digits, and which one may be shorter?
2. Could you start at the end and insert the dots one at a time? What does each insert cost?
3. Now go from left to right. You stand on the 2 in 1234567. How many digits are there from it to the end, counting the 2?
4. Can those digits be split into threes with none over? What does that say about the 2?
5. Now stand on the 3. How many are over, and which group do they finish? Show `place-dots`, then step through it.
6. The first digit also starts a group. Why does it get no dot?
7. What would happen if you cut the groups from the left? Show `cut-left`, then step through it.
8. What would the count alone do at the first digit of 123456? Show `extra-dot`, then step through it.

## Traps

- **Cutting from the left.** Ask: "Which group is allowed to be short, and where does this put it?" Let them run `left-grouping-trap`.
- **A dot before the first digit.** Ask: "In 123456, how many are over at the first digit?" Let them run `leading-dot-trap`.
- **Leaving the current digit out of the count.** Ask: "In 4500, does your count at the 5 include the 5?" Counting only the digits after it gives `450.0`. Let them run `example-1`.
- **Zero.** It is one digit, "0", with no dot. A loop that peels digits off while n is above 0 returns an empty text. Let them run `zero`.

## Prerequisites

- Turning an integer into text.
- The remainder of a division, `%`.
- Building a text piece by piece.
