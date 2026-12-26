You get a string `s` that writes out an integer or a nested list of integers. Turn it into the value it stands for.

- An integer is written in decimal, with a minus sign in front if it is negative.
- A list is written in square brackets, with commas between its items. An item is an integer or another list. A list can be empty.

If `s` is a single integer, return that integer. Otherwise `s` is a list: return it, with its items in the order they are written. In code, the value and every item in it is a `NestedInteger`, an object that holds either one integer or a list.

The picture shows the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 5 * 10^4`
- `s` contains only digits, `[`, `]`, `-` and `,`.
- `s` is always valid. It has no spaces, and no integer has a plus sign or leading zeros.
- Every integer in `s` is between `-10^6` and `10^6`.
- At most `300` lists are open at any point in `s`.
