## Pattern

A greedy pass from the largest letter down, where a run that hits the limit is broken by one smaller letter.

## Key insight

The answer should start with the largest letter, and it should use as many copies in a row as the limit allows. When copies are left over, the run has to be broken. One smaller letter is enough, and it should be the largest one that is still available, because after it the big letter can start again.

## Questions that lead there

1. Which letter should the answer begin with?
2. How many copies of it can you place before the limit stops you?
3. What must come next if copies are left over? Must it be the smallest letter?
4. Why is one break letter enough, rather than a whole run of other letters?
5. After the break, can the big letter start again?
6. If no smaller letter is left to break with, what happens to the leftover copies?

## Traps

- **Dropping the leftover copies after one break.** The largest letter can carry on after the break. Let them run `trap-aabbbb`.
- **Breaking the run with the smallest letter.** The answer then has a smaller letter at the break than it could. Let them run `trap-aaabbbccc`.

## Prerequisites

- Counting letters in a fixed array of 26 counters.
- Why a greedy choice is safe: the first letter of the answer decides the most.
