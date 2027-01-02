You are given a string `s` and an integer `k`. The length of `s` is a multiple of `k`. Turn `s` into a shorter string, one letter for every `k` letters.

Cut `s` into blocks of `k` letters, from left to right. Each letter has a value: `a` is 0, `b` is 1, and so on up to `z`, which is 25.

For each block:

1. Add up the values of its letters.
2. Take the remainder when that sum is divided by 26.
3. Write the letter that has this value.

<figure data-figure="question"></figure>

Return the letters you wrote, in the order of the blocks.

## Constraints

- `1 <= k <= 100`
- `k <= s.length <= 1000`
- `s.length` is a multiple of `k`
- `s` contains only lowercase English letters
