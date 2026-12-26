You are given a list of strings. Each string is made only of lowercase letters.

For each string, count how many different two-letter substrings it contains. A two-letter substring is a pair of neighbouring letters, read left to right, so `ab` and `ba` are different. The two letters may be equal, as in `aa`. A pair that appears several times in a string counts once.

The picture below shows the third example's string, with one of its pairs marked.

<figure data-figure="question"></figure>

Each string is counted on its own. Return one count per string, in the same order as the input list.

## Constraints

- `1 <= strings.length <= 5000`
- Each string has length at least 2 and at most 1000.
- Each string contains only the letters `a` to `z`.
