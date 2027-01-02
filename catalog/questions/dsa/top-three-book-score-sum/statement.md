You are given two lists of the same length. The first holds book names and the second holds each book's score. Entry `i` is one book: its name is `names[i]` and its score is `scores[i]`.

Choose three different books and add their scores. Return the highest total you can get.

<figure data-figure="question"></figure>

Two books can have the same score. They are still different books, so both can count. Scores can be negative, so the answer can be too.

## Constraints

- `3 <= names.length <= 10^5`
- `names.length == scores.length`
- Book names are distinct.
- `-10^9 <= scores[i] <= 10^9`
