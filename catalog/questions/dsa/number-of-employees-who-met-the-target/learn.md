## Pattern

Go through a list once and count the items that meet a condition.

## Key insight

Each employee can be judged alone, by comparing their hours with the target. So one pass over the list is enough, and the count is all we keep.

## Questions that lead there

1. Show `question`. What does the line across the columns stand for?
2. Pick one employee. What do you compare to decide whether they met the target?
3. Someone worked exactly the target. Have they met it? Which words in the question tell you?
4. Does one employee's result depend on anyone else's hours? Would sorting the list help?
5. After checking an employee, what do you need to remember?
6. Now put it together. Show `check-each`, then step through it.
7. Could you stop at the first employee who falls short? Show `stop-early`, then step through it.
8. How many comparisons do you make for `n` employees? Could you skip any?

## Traps

- **Leaving out exactly the target.** Ask: "If the target is 5 and someone worked 5, have they met it?" Let them run `single-meets`.
- **Stopping at the first employee who falls short.** Ask what that employee tells you about the ones after them. Let them run `rising`.
- **Skipping employees with 0 hours.** Ask who meets a target of 0. Let them run `zero-target`.

## Prerequisites

- Looping over a list.
- Comparing numbers with `>=`.
