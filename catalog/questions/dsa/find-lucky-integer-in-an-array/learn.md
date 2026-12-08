## Pattern

Finding values that match a rule about how often they appear, by tallying first and then checking each value.

## Key insight

The rule compares a value with its own count. So the count of each value is the only thing you need, and each count only has to be found once. After tallying, the check for each value is one comparison.

## Questions that lead there

1. For one value, what do you need to know to decide whether it is lucky?
2. If you scan the array again for every value, how much repeated work is that?
3. Once you know each value's count, what does the rule ask you to compare?
4. Is the first lucky value you find always the largest?
5. What should the answer be when no value passes the check?

## Traps

- **Treating any repeat as lucky.** Ask whether the value 3 is lucky when it appears four times. Let them run `repeated-trap`.
- **Returning the first lucky value.** Ask whether the answer is the first one found or the largest. Let them run `first-lucky-trap`.
- **Accepting at least as many copies.** Ask whether five copies of 4 make 4 lucky. Let them run `over-count-trap`.

## Prerequisites

- Counting items with a table keyed by value.
- Tracking a largest value while scanning, starting from a sentinel such as -1.
