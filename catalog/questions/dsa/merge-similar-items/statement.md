You have two lists of items. Each item is a pair `[value, weight]`. Inside one list, no value appears twice.

Merge the two lists into one. A value that appears in both lists becomes a single item whose weight is the total of its two weights. A value that appears in only one list keeps its weight.

Return the merged items as `[value, weight]` pairs, sorted by value from smallest to largest.

## Constraints

- `1 <= items1.length, items2.length <= 1000`
- Each item has exactly two numbers: `items1[i].length == 2` and `items2[i].length == 2`.
- `1 <= value, weight <= 1000`
- The values in `items1` are unique, and so are the values in `items2`.
