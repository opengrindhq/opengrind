A phone number is written in the string `number`, using digits, spaces and dashes. Rewrite it so that its digits form blocks, and join the blocks with dashes.

First, remove every space and dash, which leaves only digits. Then work from the left:

- While more than four digits remain, cut off a block of three digits.
- When four digits or fewer remain, finish with one of these:
  - two digits form one block;
  - three digits form one block;
  - four digits form two blocks of two digits each.

No block may hold a single digit. Return the reformatted number.

## Constraints

- `2 <= number.length <= 100`
- `number` contains only digits, spaces and dashes
- `number` contains at least two digits
