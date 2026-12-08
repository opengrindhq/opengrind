## Pattern

Use the total to pin down the missing role. Then count the values, so each candidate can be checked in constant time.

## Key insight

The total is the sum element twice plus the outlier. So once the sum element is chosen, the outlier is forced, and there are only as many candidates as there are distinct values.

## Questions that lead there

1. Write the total of the array in terms of the special numbers, the sum element and the outlier.
2. The special numbers add up to the sum element. What does that do to the total?
3. If you knew the sum element, what would the outlier have to be?
4. Which values can be the sum element at all?
5. When the outlier and the sum element share a value, how many copies of it must the array hold?
6. How could you check whether a value is in the array without searching the whole list each time?

## Traps

- **Same value, one copy.** Ask: "If the sum element is 2, where is the outlier, and is there a second 2?" Let them run `trap-same-value`.
- **Refusing two copies of one value.** Ask: "Can two different elements hold the same value and still play different roles?" Let them run `twin-sum-outlier`.

## Prerequisites

- Counting values, with a map from value to count.
- Writing a total in terms of unknowns and solving for one of them.
- Seeing that a check can be repeated for each distinct value without starting over.
