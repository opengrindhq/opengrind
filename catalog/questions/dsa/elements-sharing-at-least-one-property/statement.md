You are given a list of elements. Each row of `elements` has the form `[id, first, second, third]`: a unique id, then the values of three properties.

Two different elements share a property when they hold the same value in the same property. Equal values in different properties do not count, and neither does a value repeated inside one element.

<figure data-figure="question"></figure>

Return the ids of every element that shares at least one property with another element, in ascending order. If there are none, return an empty list.

## Constraints

- `1 <= elements.length <= 10^5`
- Each row has exactly four integers.
- `1 <= id <= 10^9`, and no two rows have the same id.
- `0 <= first, second, third <= 10^9`
