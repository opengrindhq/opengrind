## Pattern

Split the cost into a part that never changes and a part we can choose. Then try every run of neighbours, carrying its gcd from one end to the next.

## Key insight

A run of L values makes a 1 in L - 1 moves, one for each gap. Spreading that 1 always takes n - 1 more. So only the length of the run matters, and the shortest run with a gcd of 1 is best.

## Questions that lead there

1. Show `question`. What are the two arrays one move on the 4 and the 6 can give?
2. Suppose there is a 1 in the array. What does a move on the 1 and its neighbour do? Show `spread-a-one`, then step through it.
3. Could any plan use fewer moves than one for each value that is not 1? How many places does one move write?
4. Now there is no 1. Show `make-a-one` up to the array. Does any pair of neighbours give a 1? Do three values?
5. Step on to the first 1. How many moves did three values take? How many would five values take?
6. Show the end. Which part of the total depends on the run we picked?
7. So which run do we want? How would you find it with two loops?
8. When a run takes in one more value, do you have to read its older values again? Show `grow-runs`, then step through it.
9. Why can we stop at the first 1 from each start, but not at the first start that finds one?
10. What must be true of the array when no run gives a 1?
11. Would it be enough to check pairs of neighbours? Show `pairs-only`, then step through it.

## Traps

- **Checking neighbouring pairs only.** Ask: "Can three values share no factor when every pair does?" Let them run `trap-triple`.
- **Answering the length minus 1 whenever there is a 1.** Ask: "What if several values are already 1?" Let them run `many-ones`.
- **Counting the values of the run instead of its gaps.** Ask: "How many moves do two neighbours need to make a 1?" Let them run `pair-coprime`.
- **Keeping the first run found.** Ask: "Could a later start find a shorter one?" Let them run `example-4`.
- **Forgetting the case with no such run.** The starting value of the best length leaks into the answer. Let them run `pair-shared`.

## Prerequisites

- The gcd of two numbers, and how to work it out.
- Nested loops over the starts and ends of runs.
- Keeping the smallest value seen so far.
