## Pattern

Answer many range questions by precomputing a running total once, then combining two stored totals per query.

## Key insight

XOR undoes itself: a value XOR-ed in twice cancels out. So the XOR of everything up to the right end, combined with the XOR of everything before the left end, leaves only the range in between.

## Questions that lead there

1. How many XOR steps does one query take if you scan its range? What if there are 30,000 queries?
2. Two queries that overlap share values. Which values, and could you have stored them once?
3. Suppose you have the XOR of everything up to each position. How would you get the XOR of one range from two of them?
4. What happens to a value that appears in both of those totals?
5. Would subtracting the two stored totals give the XOR of a range? Try it on 1 and 3.

## Traps

- **Using subtraction as if it were XOR.** Ask what 1 plus 3 is and what 1 XOR 3 is. Let them run `sum-trap`.
- **Forgetting what comes before the range.** Ask whether the answer includes values before the left end. Let them run `offset-range`.
- **Missing the last value.** Ask which prefix to use at the right end. Let them run `endpoint-trap`.

## Prerequisites

- The XOR operation and its cancellation rule.
- Building a running total in one pass.
