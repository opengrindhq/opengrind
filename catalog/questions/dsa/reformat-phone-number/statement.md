A phone number is written in the string `number`, using digits, spaces and dashes. Rewrite it so that its digits form blocks, joined by dashes.

Remove every space and dash, which leaves only digits. Keep their order. Then make blocks from the left:

- While more than four digits remain, the next three digits form a block.
- When four digits remain, they form two blocks of two digits each.
- When two or three digits remain, they form one block.

<figure data-figure="question"></figure>

Return the blocks as one string, with a single dash between each block and the next. Zeros are kept, also at the start of a block.

## Constraints

- `2 <= number.length <= 100`
- `number` contains only digits, spaces and dashes
- `number` contains at least two digits
