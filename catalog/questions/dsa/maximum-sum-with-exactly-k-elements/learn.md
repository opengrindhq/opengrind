## Pattern

A greedy choice where each step's best pick sets up the next one.

## Key insight

The value you put back is one more than the number you took, so it is now the largest value in the list. Each round's best pick is therefore the largest value at that moment, and the picks climb by one each time.

## Questions that lead there

1. In one round, which number scores the most?
2. After that round, what is the largest number in the list now?
3. If you kept taking the largest number, what would the picks look like after several rounds?
4. Can you write the total as the first pick times k, plus a correction for the climb?

## Traps

- **Taking the k largest starting values.** Ask: "Does the number you put back ever become a pick?" Let them run `grow-trap`.
- **Taking the same largest value every round.** Ask: "Does the list change after a round?" Let them run `same-max-trap`.
- **A single number.** With one element, every round takes that element and it keeps growing. Let them run `lone-max`.

## Prerequisites

- Finding the largest value in a list.
- Adding up an arithmetic run of numbers.
