## Pattern

Dynamic programming over subsequences, with one best total for each position. Rewriting the rule gives each position a single number, and a Fenwick tree over those numbers finds the best earlier total quickly.

## Key insight

Take the position away from each value. A rise of at least the distance then means that the adjusted value never drops. So each position needs only the largest total among earlier positions whose adjusted value is not larger than its own.

## Questions that lead there

1. Show `question`. Why is 4 then 9 balanced, and 4 then 1 not?
2. A new value arrives. What must you know about a balanced subsequence to add this value to it? What can you forget?
3. Let's call the largest sum ending at a position its best total. Show `check-pairs`, then step through it. At the last step, why does 9 extend the 4 and not the 1?
4. What should happen when every total it may extend is negative?
5. How many pairs is that for 100,000 positions?
6. Could we compare only the values? Show `distance-forgotten`, then step through it. At which position does it go wrong, and why?
7. Write the rule with `p` and `q`. Can you move things so that one side depends on `q` alone, and the other on `p` alone?
8. Show `never-drop`, then step through it. Before each step, work out the adjusted value and say which earlier ones turn green. At the last step, why does the equal 3 count?
9. What does every position ask about the adjusted values before it? If the totals were stored in order of adjusted value, which stretch would it read?
10. Show `blocks` one stage at a time. Which blocks make up ranks 1 to 5? Which ones take a new total at rank 5?
11. Show `totals-in-blocks`, then step through it. Before each step, ask what the green blocks give. When 5 arrives, why does block 6 keep its 6?

## Traps

- **Comparing only the values.** Ask how far apart the two positions are. Let them run `six-with-gaps`: joining the two 6s gives 21, not 15.
- **Refusing a rise exactly equal to the distance.** Ask whether an equal adjusted value is a drop. Let them run `two-ascending`.
- **Adding a negative total.** Ask whether the value could start alone. Let them run `six-with-gaps`: it gives 14, not 15.
- **Starting the answer at 0.** Ask what to return when every value is negative. Let them run `ascending-negatives`.
- **Keeping totals in 32 bits.** In C++ or Java, let them run `climbing`.

## Prerequisites

- What a subsequence is, and how it differs from a stretch of neighbours.
- One best answer for each ending position, as in the longest increasing subsequence.
- Sorting, and writing a small number as a sum of powers of two.
