You are given two lists of the same length. The first holds book names and the second holds each book's score. Entry `i` is one book: its name is `names[i]` and its score is `scores[i]`.

Return the highest total score you can get by choosing any three different books and adding their scores. Each book's score counts at most once. Scores can be negative, so the answer can be too.

## Constraints

- `3 <= names.length <= 10^5`
- `names.length == scores.length`
- Book names are distinct.
- `-10^9 <= scores[i] <= 10^9`
