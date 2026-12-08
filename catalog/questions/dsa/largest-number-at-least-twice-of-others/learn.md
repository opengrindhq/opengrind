## Pattern

Find the biggest value and the value it has to beat, in one pass over the list.

## Key insight

Only the largest value and the second largest value decide the answer. The largest must be at least twice the second largest, and that is enough for every other number too, since none of them is bigger than the second largest.

## Questions that lead there

1. Which number is the hardest for the largest one to beat?
2. If the largest is at least twice the second largest, can any other number break the rule?
3. What do you need to remember about the largest as you read the list?
4. When a new largest shows up, what happens to the old one?
5. What should the comparison be when a value is exactly twice the other?

## Traps

- **Comparing with the smallest.** Ask which number the largest has to beat. Let them run `middle-trap`.
- **Requiring strictly more than twice.** Ask what the question says about a value that is exactly twice. Let them run `exactly-twice`.

## Prerequisites

- Looping over a list with its positions.
- Keeping a running maximum.
