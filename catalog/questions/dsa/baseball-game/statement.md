A score sheet starts blank. Work through the list `operations` from front to back, applying each entry:

- An integer `x` records a new score of `x`.
- `+` records a score equal to the total of the two most recent scores.
- `D` records a score equal to twice the most recent score.
- `C` deletes the most recent score.

After every entry has been applied, return the total of the scores that remain. All entries are valid, and the total plus every intermediate score fits in a 32-bit integer.

## Constraints

- `1 <= operations.length <= 1000`
- Every entry is `"C"`, `"D"`, `"+"`, or an integer written as a string, from `-30000` to `30000`.
