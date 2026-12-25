## Pattern

Simulate the rule with a min-heap: take out the two smallest numbers, put the new one back, and repeat.

## Key insight

An operation only needs the two smallest numbers, but the number it makes can belong anywhere in the order. A min-heap keeps the smallest on top while new numbers arrive, without sorting the rest.

## Questions that lead there

1. Show `question`. Which two numbers does the first operation use, and what do they make?
2. Do you ever have a choice of which numbers to combine? So what is left to work out?
3. How would you find the two smallest each time, with no cleverness at all? Show `sort-again`, then step through it.
4. Where did the new number land after each sort? How many numbers did we sort to move it?
5. What if we sort only once and add new numbers at the end? Show `sort-once`, then step through it. Which number waited too long?
6. How many operations can there be for 200,000 numbers? What does a sort for each one cost?
7. Does an operation care about the order of the numbers it doesn't use?
8. What would hand you the smallest number and take in a new one, both quickly? Show `heap-steps`, then step through it.
9. The heap's top has reached k. How do you know that every other number has too?

## Traps

- **Leaving the new number at the end.** Ask: "Could the new number be smaller than one that is waiting?" Let them run `queue-trap`.
- **Combining a number that equals the threshold.** Ask: "Does a number equal to k still need work?" Let them run `exact-threshold-trap`.
- **Overflow.** Ask how large the new number can get, and what a 32-bit integer does with it. Let them run `overflow-merge` in C++ or Java. Python and JavaScript numbers don't overflow here.

## Prerequisites

- Sorting a list, and what it costs.
- Heaps, and what a min-heap gives you: take out the smallest, put in any number.
