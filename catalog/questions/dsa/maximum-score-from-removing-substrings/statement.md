You have a string `s` and two point values, `x` and `y`. You may remove two adjacent letters that read `"ab"`, which scores `x` points, or two adjacent letters that read `"ba"`, which scores `y` points. After a removal, the letters on either side of the gap join up, so new pairs can form.

The order you remove pairs in can change the total. Return the most points you can collect by choosing which pairs to remove, and in what order.

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= x, y <= 10^4`
- `s` contains only lowercase English letters.
