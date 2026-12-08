## Pattern

Count how often each digit appears, then build the answer from those counts with a few simple rules.

## Key insight

Each digit with two copies can sit on both sides of the centre. Whatever is left over with an odd count can sit alone in the middle. Zeros are the only digits that cannot start the number, so they join the answer only after a nonzero digit.

## Questions that lead there

1. Does the order the digits come in matter, or only how many of each there are?
2. Which digits can go on both sides of the centre, and how many copies can each one give?
3. What is left over after that, and where can it go?
4. Which digit should be the leftover one, if you have a choice?
5. What happens when the only digits you can place are zeros?

## Traps

- **Zeros at the front.** Ask what the first digit of the answer must be. Let them run `zeros-cannot-lead`.
- **Any digit in the middle.** Ask how many copies of the middle digit are left after the pairs are placed. Let them run `even-counts-no-middle`.
- **All zeros.** Ask what the answer is when the input is only zeros. Let them run `only-zeros`.

## Prerequisites

- Counting with an array or a map.
- Building a string from pieces, and reversing it.
