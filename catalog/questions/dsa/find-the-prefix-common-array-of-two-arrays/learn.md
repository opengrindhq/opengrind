## Pattern

One pass over both lists, with a flag for each number in each list and a running count of the shared ones.

## Key insight

A number becomes shared at the later of its two positions, and stays shared. So only the two numbers that arrive at a position can change the count.

## Questions that lead there

1. Show `question`. What is the answer at the first position, and at the second?
2. How would you work out each answer with no cleverness at all? Show `each-prefix`, then step through it.
3. In each row of the grid, how many positions are new, and how many were read before?
4. Take the number 4. At which position does it start to count? Can it ever stop counting?
5. So at one position, which numbers can join the count, and how many at most?
6. A new number arrives from `a`. What must you remember to know whether `b` has shown it?
7. Show `lights`, then step through it. Before each step, ask which numbers will turn green.
8. At one step both lists show the same number. How much does the count go up, and why?
9. How much work is one position now?

## Traps

- **Checking only the number from the first list.** Ask: "What if a number comes in the first list early and in the second list later?" Let them run `reversed-pair`.
- **Counting a matching pair twice.** Ask: "When the two new numbers are the same, how many numbers became shared?" Let them run `same-first-value`.
- **Comparing the two new numbers only with each other.** Ask: "Must a number sit at the same position in both lists to be shared?" Let them run `disjoint-start`.

## Prerequisites

- Lists and a single pass over them.
- Flags, or a set, for the numbers seen so far.
