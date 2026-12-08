## Pattern

Every number of one group is combined with every number of another group, so each number's count of appearances decides whether it survives.

## Key insight

XOR cancels a value that appears an even number of times. Each number of one array shows up once per number of the other array, so only the lengths' parities matter. The answer is at most two XORs over whole arrays.

## Questions that lead there

1. How many pair results does one number from the first array take part in?
2. What does XORing the same value an even number of times do?
3. Which numbers survive when the second array has an odd length?
4. What changes when both lengths are odd, or both even?
5. Does the order of the numbers inside each array matter?

## Traps

- **Using only one array's numbers.** Ask: "Does the second array's XOR ever survive?" Let them run `one-term-trap`.
- **Checking the wrong array's length.** Ask: "Which array's length decides how often a first-array number appears?" Let them run `parity-trap`.
- **XORing everything together.** Ask: "Does each number appear once, or once per partner?" Let them run `all-elements-trap`.

## Prerequisites

- Bitwise XOR and its cancelling property.
- Counting how many pairs each element belongs to.
