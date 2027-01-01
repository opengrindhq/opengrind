Each test case is the first letter of a name and three marks. `initials[i]` is the letter and `marks[i]` is its row of three marks.

For each test case, find the average of the three marks and keep only its whole part. Any fraction is dropped, never rounded up.

<figure data-figure="question"></figure>

Return a list with one string for each test case, in the same order. Each string is the letter, one space, and the whole part of the average.

## Constraints

- `initials` and `marks` have the same length `T`, with `1 <= T <= 10`
- Each initial is a single uppercase letter from `A` to `Z`
- Each row of `marks` has exactly 3 integers, each with `0 <= value <= 100`
