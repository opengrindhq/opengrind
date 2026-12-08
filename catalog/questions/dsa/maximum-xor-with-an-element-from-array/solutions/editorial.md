## Scan every number for every query

For each query, look at every number in the array. Skip the numbers above the query's limit. Among the rest, keep the largest XOR with the query's number. If no number is allowed, the answer is -1. This is correct, because every allowed number is checked. But with 100,000 numbers and 100,000 queries, that is about 10 billion checks. It is too slow for the largest inputs. Time is O(n * q), space O(1).

## Sort, then answer with a binary trie as the limit grows

Sort the numbers. Sort the query positions by limit. Walk through the queries in that order. Before answering each query, add every number not yet added that is at most its limit. Each number goes into a binary trie of its bits, from the top bit down to bit 29.

To answer a query, start at the top bit. At each bit, prefer the child whose bit is the opposite of the query's bit, since that makes the XOR's bit equal to 1. If that child does not exist, take the other child. The bits collected along the walk give the answer. If no number has been added yet, the answer is -1.

It is correct for two reasons. The allowed set only grows as the limit grows, so each number is added once and stays. And a higher bit is worth more than all the lower bits together, so choosing the opposite bit at each level is always the best choice. Time is O((n + q) * 30), and space is O(n * 30) for the trie nodes.

On Example 1, `nums = [7, 2, 9, 12]` and `queries = [[10, 8], [3, 1], [6, 20]]`. The sorted numbers are 2, 7, 9, 12. The queries sorted by limit are [3, 1], then [10, 8], then [6, 20].

| Query | Limit | Numbers added | Best partner | Answer |
|---|---|---|---|---|
| [3, 1] | 1 | none | none | -1 |
| [10, 8] | 8 | 2, 7 | 7 (7 XOR 10 = 13) | 13 |
| [6, 20] | 20 | 9, 12 | 9 (9 XOR 6 = 15) | 15 |

Put the answers back in input order: [13, -1, 15].
