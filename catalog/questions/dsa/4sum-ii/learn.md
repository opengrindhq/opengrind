## Pattern

Split a four-way choice into two halves, count the sums of one half in a map, and look up what each sum of the other half needs.

## Key insight

A tuple's total is the sum of its first two numbers plus the sum of its last two. It is zero only when the first sum is the second with its sign flipped. So all we need about the first half is how many pairs make each sum.

## Questions that lead there

1. Show `question`. Can you find one tuple that adds up to zero? Is there another?
2. How would you count them all with no cleverness? Show `every-tuple`, then step through it.
3. How many tuples is that with 200 numbers in each list?
4. In that picture, what does every row add up again?
5. Say the numbers from the last two lists sum to -5. What must the numbers from the first two sum to?
6. Does it matter which two numbers made that 5?
7. Two pairs from the first lists both sum to 5. How many tuples does one -5 finish?
8. So what do you need to remember about the first two lists? Show `pair-counts`, and step through it until the table is full.
9. Now take the pairs of the last two lists. What do you look up for each one? Step through the rest.
10. In the third lookup the table has no 7. Which tuples does that rule out?
11. How many sums and lookups is that with 200 numbers in each list?

## Traps

- **Keeping each sum once.** Ask: "If two pairs make the same sum, how many tuples does one lookup find?" Let them run `repeated-sums-trap`.
- **Looking up the sum instead of its opposite.** Ask: "The last two add up to -2. What must the first two add up to?" Let them run `repeated-sums-trap`.
- **Dropping repeated numbers from a list.** Ask whether equal numbers at different positions give different tuples. Let them run `all-zero-pairs`.
- **Starting an inner loop after the outer position.** That fits a search in one list. Here each list has its own positions. Let them run `example-2`.

## Prerequisites

- Nested loops, and counting how often something occurs.
- A hash map from a key to a count, and what a lookup costs.
