You have two lists of items, `items1` and `items2`. Each item is a pair `[value, weight]`. Inside one list, no value appears twice, and the items can be in any order.

Merge the two lists into one. A value in both lists becomes a single item whose weight is the sum of its two weights. A value in only one list keeps its weight.

Return the merged items as `[value, weight]` pairs, sorted by value from smallest to largest.

<figure data-figure="question"></figure>

## Constraints

- `1 <= items1.length, items2.length <= 1000`
- `items1[i].length == items2[i].length == 2`
- `1 <= value, weight <= 1000`
- The values in `items1` are unique, and so are the values in `items2`.
