There are `n` people, numbered from `1` to `n`. Some of them dislike each other. Each entry `[a, b]` in `dislikes` means that persons `a` and `b` dislike each other.

Return `true` if the people can be split into two groups so that no two people who dislike each other are in the same group. Otherwise return `false`.

The picture shows the first example.

<figure data-figure="question"></figure>

The groups can be of any size, and one may be empty. A person may have no dislikes at all.

## Constraints

- `1 <= n <= 2000`
- `0 <= dislikes.length <= 10^4`
- `dislikes[i].length == 2`
- `1 <= a, b <= n` and `a != b` for each pair `[a, b]`.
- Two people are listed together at most once.
