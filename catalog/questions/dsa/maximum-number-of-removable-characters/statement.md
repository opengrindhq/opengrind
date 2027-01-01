You get two lowercase strings `s` and `p`. The string `p` is a subsequence of `s`, which means `p` can be read off `s` by deleting some characters and keeping the rest in order. You also get `removable`, a list of distinct indices into `s`.

<figure data-figure="question"></figure>

Choose a count `k` from `0` up to the length of `removable`. Delete the characters at the first `k` indices listed in `removable`, and leave every other character in place. Then check whether `p` is still a subsequence of what remains.

Return the largest `k` for which `p` is still a subsequence after those deletions.

## Constraints

- `1 <= p.length <= s.length <= 10^5`
- `0 <= removable.length < s.length`
- `0 <= removable[i] < s.length`
- `p` is a subsequence of `s`
- `s` and `p` consist of lowercase English letters
- Every value in `removable` differs from the others.
