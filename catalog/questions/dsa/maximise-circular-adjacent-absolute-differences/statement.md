You are given a circular array of integers `arr`. You may put its elements in any order you like. Once they are arranged, the array is a circle: the last element is next to the first. Every element has two neighbours, and the single element of a one-element array is its own neighbour.

For each pair of neighbours, take the absolute difference between them, then add up all of these differences around the circle.

Return the largest total you can get by choosing the order.

## Constraints

- `1 <= arr.length <= 5000`
- `1 <= arr[i] <= 10^5`
