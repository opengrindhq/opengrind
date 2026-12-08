Each test case gives an uppercase letter from `A` to `Z`, the first letter of a name, and three marks.

For each test case, return a string made of that letter, one space, and the whole part of the average of the three marks: the sum divided by 3, with any fraction dropped. Return the strings in the same order as the test cases.

The function takes `initials`, one letter per test case, and `marks`, one row of three values per test case.

## Constraints

- `initials` and `marks` have the same length `T`, with `1 <= T <= 10`
- Each initial is a single uppercase letter from `A` to `Z`
- Each row of `marks` has exactly 3 integers, each with `0 <= value <= 100`
