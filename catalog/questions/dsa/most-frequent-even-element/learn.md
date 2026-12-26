## Pattern

Counting with a hash map, keeping only the values that can win, then choosing the best count with a rule for ties.

## Key insight

Only even numbers can be the answer, so only they need a count. One pass gives every count. Then the higher count wins, and the smaller number wins a tie.

## Questions that lead there

1. Show `question`. Which number appears most often here? Can it be the answer?
2. How would you count one number's copies when they are scattered? What if equal numbers stood side by side?
3. Show `runs`, then step through it. How do we get a run's count from where it starts and ends?
4. At the last step two numbers tie. Why is it right to leave the best alone?
5. Sorting did more than we needed. What did we really want to know about each even number?
6. When you read an even number, what must you look up, and what do you change? Show `counting`, then step through it.
7. What happens to an odd number in that pass?
8. The counts are ready, but the numbers are not in order. What could go wrong on a tie? Show `choosing`, then step through it.
9. What do you return when nothing was counted?

## Traps

- **Giving a tie to the wrong number.** Keeping the first number seen, or the larger one, both go wrong. Ask: "Two numbers have the same count. Which one does the statement want?" Let them run `tie-break-trap`.
- **Counting the odd numbers too.** Finding the most common number of all and then checking whether it is even misses the answer. Let them run `odd-majority-trap`.
- **Forgetting that 0 is even.** Code that skips 0 finds nothing to return. Let them run `zero-alone`.
- **Returning 0 when there is no even number.** A best that starts at 0 is returned unchanged. Let them run `all-odds-no-answer`.

## Prerequisites

- A single pass over an array.
- Looking up and changing a value in a hash map.
- Checking whether a number is even with the remainder after dividing by 2.
