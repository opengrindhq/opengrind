## Pattern

Count the copies of each value, then place the groups greedily, most copies first.

## Key insight

A value is counted at its first position and at every one after it, so its cost depends only on where it starts. The groups placed before it are all that hold it back, so the biggest groups go first.

## Questions that lead there

1. Show `question`. Why is the last prefix count 4, whatever order you choose?
2. How would you find the best order with no cleverness at all? Show `every-order`, then step through it.
3. In those three orders, what changed when 8 came earlier?
4. How many orders do ten different numbers have?
5. Show `count-by-value` up to the shaded rows. Which cells does one value add to the total?
6. Does a second copy of a value add anything? Show the rows measured.
7. So where do you want each new value to start, and what can hold it back?
8. Which group would you place first? Show `smallest-first`, then step through it. Why did the rows get so long?
9. Now show `largest-first`, then step through it. How many positions are filled before each new value?
10. Could any other order start the third value later?

## Traps

- **Placing the smallest groups first.** Ask: "After a group of one, how soon does the next value start?" Let them run `ascending-trap`: it gives 14, and the best is 10.
- **Sorting the numbers and stopping there.** Equal values end up together, but the groups are in order of value, not size. Let them run `blocks`: it gives 29, and the best is 20.
- **Taking one copy of each value in turn.** Ask: "Did the second and third values have to start so soon?" Let them run `two-tied-values`: it gives 30, and the best is 18.
- **Adding the group's size.** The sizes always add up to the length of the list. Ask at how many positions the value is counted. Let them run `rising`: it gives 8, and the answer is 36.
- **A total in 32 bits.** Ask how big the total gets when all 100,000 numbers differ. Let them run `all-distinct-row` in C++ or Java.

## Prerequisites

- Counting how often each value appears, with a hash map.
- Sorting a list of numbers from largest to smallest.
