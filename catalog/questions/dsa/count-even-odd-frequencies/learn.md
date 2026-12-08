## Pattern

Count how often each value appears once, then sort the values by the parity of their totals.

## Key insight

Whether a value counts as odd or even depends only on how many times it appears in the whole list. Its position does not matter, and neither do the other values. So one tally of every value answers the question.

## Questions that lead there

1. If there were only one distinct value, how would you answer?
2. What does a value's number of appearances have to do with whether it is odd or even?
3. How many passes over the list do you need to know each value's total?
4. What changes if you count each array position instead of each value?
5. Once every total is known, how do the two answers come out?

## Traps

- **Counting positions instead of values.** Ask: does the answer count array slots or distinct values? Let them run `mixed-triple`.
- **Treating any repeat as even.** Ask: what parity is three? Let them run `triple-only`.

## Prerequisites

- Dictionaries or maps keyed by value.
- Odd and even numbers, found with the remainder after dividing by two.
