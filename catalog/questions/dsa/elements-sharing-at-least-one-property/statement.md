You are given a list of elements. Each element has a unique id and three properties, called first, second and third.

Two elements share a property when they have the same value in that same property. An equal value in different properties does not count. Repeated values inside one element do not count either, because an element needs a different element to match with.

Return the ids of every element that shares at least one property with another element. Sort the ids in ascending order. If no element shares a property, return an empty list.

Each row of `elements` has the form `[id, first, second, third]`.

## Constraints

- `1 <= elements.length <= 10^5`
- Each row has exactly four integers, in the form `[id, first, second, third]`.
- `1 <= id <= 10^9`, and no two rows have the same id.
- `0 <= first, second, third <= 10^9`
