## Check every arrangement

Generate every ordering of the numbers 1 to n, and count the ones where each position passes the test: the number divides the position, or the position divides the number. This is correct, because the rule is about each position and the number in it, nothing else.

It is also far too slow. There are n! orderings, and 15! is over a trillion. Even n = 10 has over three million.

## Place numbers position by position

Fill position 1, then position 2, and so on. At each position, try every unused number that passes the test, and add up the ways to finish from there. Trying only numbers that pass the test cuts the search down a lot. But two different orders can reach the same set of used numbers and then finish in exactly the same ways, so the same work is repeated. The search is still correct. Because so few numbers pass the test at each position, it visits under a million partial arrangements at n = 15, so it fits the limit here. The repeated work is still there, and the next approach removes it.

## Count by set of used numbers

Only the set of used numbers matters for what comes next, so keep one count for each set. Store each set as a bitmask: bit `v - 1` is set when number `v` is used. The next position is the number of used numbers plus one. Walk the sets in order. From a set with a count, add each unused number that passes the test at the next position. The answer is the count for the set of all n numbers.

There are 2ⁿ sets and n choices for each, so the time is O(2ⁿ × n) and the space is O(2ⁿ). At n = 15 that is about half a million steps.

On the first example, `n = 3`, the count for each set of used numbers:

| Numbers used | Ways |
|---|---|
| none | 1 |
| {1}, {2}, {3} | 1 each |
| {1, 2} | 2 |
| {1, 3} | 1 |
| {2, 3} | 1 |
| {1, 2, 3} | 3 |

The answer is 3.
