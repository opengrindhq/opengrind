## Pattern

Produce a sequence where each item follows from the one before it, without sorting the whole set.

## Key insight

Each number has a clear next number in the order: its first child if one fits, otherwise a step up from the last digit that can still be raised. The sequence can be generated from the current number alone.

## Questions that lead there

1. Write the answer for a small n, such as 30. Which numbers sit right after 1?
2. Is 10 bigger or smaller than 2 in this order? What decides that?
3. If the current number has no child inside n, where could the next one be?
4. What happens to the number 19 when n is 25? What do you have to remove before adding one?
5. Can you decide the next number from the current one alone, with no list kept?

## Traps

- **Numeric order.** Ask whether 10 comes before 2 in your output. Let them run `eleven`.
- **Dropping to the leading digit.** Ask what comes after 12 when n is 12. Let them run `twelve`.
- **Ignoring the limit.** Ask what happens to the walk when the number is at least n. Let them check `hundred`.

## Prerequisites

- Comparing digit strings alphabetically.
- Integer division and remainder by ten.
- Reasoning about an O(n) walk that never builds a second list.
