## Pattern

Go through a list once and count the items that pass a test.

## Key insight

Each employee can be judged alone, so the answer is the number of employees who pass the test. One pass over the list is enough, and nothing needs to be stored.

## Questions that lead there

1. What is the test for one employee? Is "at least" the same as "more than"?
2. Does an employee's result depend on anyone else's hours?
3. If you check every employee once, what do you need to remember at the end?
4. What happens if you stop early? Is the list in any order?

## Traps

- **Strict comparison.** Ask: "If the target is 5 and someone worked 5, have they met it?" Let them run `single-meets`.
- **Stopping at the first miss.** Ask what the employees after a short one have done. Let them run `rising`.
- **Treating zero as special.** Ask whether a target of zero needs its own rule. Let them run `zero-target`.

## Prerequisites

- Looping over a list and counting matches.
- Comparing numbers with `>=`.
