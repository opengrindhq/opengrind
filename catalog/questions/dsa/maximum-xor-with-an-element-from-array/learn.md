## Pattern

Offline queries against a growing set. Sort the work so the set only grows, then answer maximum-XOR questions against it.

## Key insight

Once the queries are sorted by limit, each number joins the allowed set once and never leaves. A structure over the bits of the allowed numbers can then find the best partner for any query. It chooses, bit by bit from the top, the opposite bit whenever one exists.

## Questions that lead there

1. Take one query alone. Which numbers are allowed, and how would you find the partner that gives the largest XOR?
2. Checking every number is correct. How many checks is that for 100,000 numbers and 100,000 queries?
3. Compare two queries with limits 5 and 50. Does the second query's allowed set contain the first query's?
4. If you handle the queries from the smallest limit upward, what happens to the set of allowed numbers?
5. For a fixed query, which bit of the partner matters most, and why?
6. How could you store the allowed numbers so that picking the opposite bit at each level is quick?

## Traps

- **Strict comparison.** The candidate uses below the limit instead of at most it. Ask: what does the statement say about a number equal to the limit? Let them run `equal-limit`.
- **Empty answer.** The candidate starts the best value at 0, or reuses an earlier answer, when nothing qualifies. Ask: what should a query return when no number is allowed? Let them run `limit-below-all`.
- **Input order.** The candidate answers queries in the order given, so a small limit sees numbers meant for a large one. Ask: what happens to the allowed set if the queries come in a different order? Let them run `unsorted-mixed`.
- **Narrow bits.** The candidate fixes the bit width below 30, so large values lose their top bit. Ask: how many bits does one billion need? Let them run `value-limit-pair`.

## Prerequisites

- XOR, and how it works one bit at a time.
- Sorting values together with their original positions, so answers can be returned in input order.
- A simple tree where each node holds up to two children.
