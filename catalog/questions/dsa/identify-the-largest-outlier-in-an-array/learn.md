## Pattern

Count the values in a hash map, then let the total work out the one outlier each sum element allows.

## Key insight

The total is the sum element twice, plus the outlier. So once the sum element is chosen, only one outlier is possible: the total minus twice the sum element. One look-up says whether the list has it. When it equals the sum element, the count must be at least two.

## Questions that lead there

1. Show `question`. If 20 is the outlier, which element is the sum of the others?
2. How would you test one choice of sum element and outlier?
3. How many such choices are there? Show `every-pair`, then step through it.
4. How many pairs do 100,000 numbers have?
5. The special numbers add up to the sum element. What does that say about the total?
6. Say the sum element is 3 and the total is 6. What must the outlier be?
7. How can you tell whether a value is in the list without reading the list again?
8. Show `one-outlier`, then step through it. Why does one look-up settle a whole row?
9. At sum element 2, the list does have a 2. Why is it refused?
10. What would the list need for that 2 to be accepted? Show `shared-value`, then step through it.

## Traps

- **One element in both roles.** Ask: "If the sum element is 2, where is the outlier, and is there a second 2?" Let them run `trap-same-value`.
- **Refusing two copies of one value.** Ask: "Can two different elements hold the same value and still play different roles?" Let them run `twin-sum-outlier`.
- **Taking the largest value as the outlier.** Ask: "If 3 is the outlier, what do the others add up to?" Let them run `trap-same-value`.
- **Starting the best outlier at 0.** Ask: "What if every possible outlier is negative?" Let them run `example-3`.

## Prerequisites

- Counting with a hash map, and looking up a key.
- Writing a total as a sum of unknown parts, and solving for one of them.
- Nested loops, and why trying every pair costs n squared.
