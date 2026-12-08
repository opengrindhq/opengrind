## Scan every subset

Each choice of k numbers is a subset of 1 to n. So list all 2ⁿ subsets, using the bits of a counter to pick the numbers in each one, and keep the ones with exactly k numbers. It is correct, but most subsets have the wrong size and are thrown away. Scanning costs O(n × 2ⁿ) time. At n = 20 that is about a million subsets, which still fits the time limit, so this approach passes. It is wasteful, though, because most subsets have the wrong size, and the work grows fast as n grows.

## Build choices in increasing order

Choose the first number, then choose the rest from the numbers after it. Keep going until the choice has k numbers, record a copy, and take the last number back out to try the next one. Stop each loop early once too few numbers remain to fill the choice, so no branch is a dead end. Because each choice only ever picks larger numbers next, every choice is built exactly once and written in increasing order.

Walk through n = 4 and k = 3. Start with 1, then 2, then 3: the choice [1, 2, 3] is full, so record it. Take 3 back out and try 4: [1, 2, 4] is recorded. Take 4 back out, and the choice with 2 has no more numbers, so take 2 out and try 3 with 4 after it: [1, 3, 4]. Finally, starting at 2 gives [2, 3, 4]. Four choices in total.

The time is O(k × C(n, k)): each answer costs k steps to write, so the work is set by the answer's size. The extra memory is the current choice and the recursion, O(k), not counting the output. At n = 20 and k = 10 there are 184,756 choices, and this approach reaches each one without wasted branches.
