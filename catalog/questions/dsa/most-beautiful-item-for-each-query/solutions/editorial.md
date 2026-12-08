## Scan the items for each budget

For a budget, every item that costs no more than it is a candidate. Keep the highest beauty among them. Doing that for every budget gives the right answers.

The work repeats. With 100,000 items and 100,000 budgets, that is about 10 billion checks: O(n × q) time, O(1) space.

## Sort by price, keep a running best, and search

Sort the items by price. Now the items a budget can buy form a prefix of the sorted list. Walk the list once and record the best beauty seen so far at each position. That record is the best beauty of the prefix ending there.

For a budget, find where the affordable prefix ends with a binary search over the prices. Its last item is the last one priced at most the budget. The answer is the recorded best at that position, or 0 if the prefix is empty.

Walk through the first example. Its items sorted by price are (2, 7), (4, 10), (6, 12), (9, 3). The recorded best is 7, 10, 12, 12.

- Budget 1: no item costs 1 or less, so the answer is 0.
- Budget 2: the prefix is the first item, so the answer is 7.
- Budget 5: the prefix is the first two items, so the answer is 10.
- Budget 9: the prefix is all four items, so the answer is 12.

Sorting costs O(n log n). Each budget then takes one O(log n) search, so the total is O(n log n + q log n) time and O(n) space.
