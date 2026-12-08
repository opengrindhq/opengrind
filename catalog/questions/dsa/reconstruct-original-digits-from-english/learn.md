## Pattern

Count the letters first, then read the digits in an order where each count is taken away from the ones that share its letters.

## Key insight

Some letters belong to only one digit word. The letter z is only in zero, w only in two, u only in four, x only in six and g only in eight. Those five counts can be read straight away. Each of the other digit words shares a letter with one of them, so that shared count has to come out before the rest can be read.

## Questions that lead there

1. Which digit words have a letter that none of the other words use?
2. If you count the letter o, what does that count include?
3. Which digits can you read with no help from the others?
4. Once you know zero, two and four, what is left of the count for o?
5. Once you know eight, which count still includes the letter h from eight?
6. Can you get all ten counts from the five letters you read first and the totals that are left?

## Traps

- **Reading a count straight from its letter.** The o in zero, two and four must come out before one is read. Let them run `trap-zeros-scrambled`.
- **Taking the digit words in order from zero to nine.** An early word can use the letters a later word needs. Let them run `trap-noentwi`.

## Prerequisites

- Counting items in a hash table or a fixed array of counters.
- Solving a small chain of equations by taking known values away from totals.
