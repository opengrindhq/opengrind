## Pattern

Add up a cost per item, where each item's cost depends only on that item and not on the others.

## Key insight

Each element is independent. Its cost is 0 if it is already a multiple of 3, and otherwise exactly 1, because one step either up or down reaches the nearest multiple from either side. No element costs more than one.

## Questions that lead there

1. For one element, what is the smallest number of single steps that makes it a multiple of 3?
2. Does the element's remainder decide whether one step up or down is enough?
3. Could any element need two steps?
4. So what is the total cost of the whole list?

## Traps

- **Charging the remainder.** Ask whether a step can go up as well as down. Let them run `remainder-two`.
- **Counting every element.** Ask whether an element that is already right needs a step. Let them run `all-multiples`.

## Prerequisites

- Remainders when dividing by a number.
- Summing a cost over a list.
