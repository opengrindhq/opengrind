## Pattern

A k-way merge with a min-heap, stopped early. Keep one candidate for each sorted array, take the smallest, and refill from the array it came from.

## Key insight

An array never goes down, so nothing in it is smaller than its front, the first value not taken yet. The smallest value left is therefore always one of the fronts. The heap needs one value for each array, however long the arrays are.

## Questions that lead there

1. Show `question`. Which value is in place 5, and how did you find it?
2. How would you do it with no cleverness? Show `sort-all`, then step through it. Which of that sorting did we not need?
3. Forget k for a moment. Where can the smallest value of all be? Show `fronts`, one stage at a time.
4. You take that value. Which value could be the smallest now that could not be before?
5. So what must happen each time you take a value from an array?
6. What do you need to store next to each value to do that?
7. Show `take-fronts`, then step through it. Before each step, ask which value goes next.
8. What happens when an array has nothing left? What happens when two fronts are equal?
9. We stop with three values left. How do we know none of them belongs in an earlier place?
10. Show `dropped`, then step through it. What did this version forget?
11. How many values does the heap hold at most? So what does one step cost?

## Traps

- **Putting no new front in the heap.** Ask which value could be the smallest after the first is taken. Let them run `runs-ahead-trap`.
- **Counting a repeated value once.** Ask how many places two 2s take. Let them run `example-4`: counting 2 once returns 7, and the answer is 6.
- **Reading past the end of an array.** Ask what the next value is after the last one. Let them run `example-2` without the length check.
- **Being one place off.** Ask which place position 0 is. Let them run `example-1`: reading position 5 of the sorted list returns 7, and the answer is 5.

## Prerequisites

- What a min-heap gives back, and what putting in and taking out cost.
- Storing a value together with where it came from, as a tuple or a small array.
- Merging two sorted lists by comparing their fronts.
