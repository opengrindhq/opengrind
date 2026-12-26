## Pattern

Sort a list, remove the same number of values from each end, and take the mean of the ones kept.

## Key insight

The values to remove are the smallest and the largest, and in a sorted list those are at the two ends. How many go from each end depends only on the length.

## Questions that lead there

1. Show `question`. Which values must go? How many is 5% of a list of 20?
2. Would it work to remove the first and the last value of this list? Show `by-position`, then step through it. What went wrong with the 100?
3. How could you find the right values by reading the list again and again? How many times would you read a list of 1,000 values?
4. How could you arrange the list so that every value to remove is at an end? Why can't a smallest value be anywhere else then?
5. Show `ordered-ends`, then step through it. Where was the 100 before, and where is it now?
6. What do you divide the total by? Why not by 20?
7. Now the list has 40 values. How many go from each end? Show `two-each-end`, then step through it.
8. Two of the smallest values are equal. Does it matter which copy goes?

## Traps

- **Removing by place in the given list.** Ask: "What if the largest value sits in the middle of the list?" Let them run `unsorted-trap`.
- **Removing one value from each end, whatever the length.** Ask: "Is 5% of 40 values just one value?" Let them run `two-each-end-trap`.
- **Dividing by the full length.** Ask: "How many values are left after you remove the ends?" Let them run `all-equal-twenty`.
- **Removing every copy of the smallest and largest value.** Ask: "If two values are 8 and one must go, what happens to the other?" Let them run `example-3`.
- **Losing the fraction.** In C++ and Java, ask: "What does dividing two integers give?" Let them run `example-1`.
- **A JavaScript sort with no compare function.** Ask: "How does a plain sort order 10 and 2?" Let them run `unsorted-trap`.

## Prerequisites

- Sorting a list of numbers.
- Reading a list by index.
- What a mean is: the total divided by how many values there are.
