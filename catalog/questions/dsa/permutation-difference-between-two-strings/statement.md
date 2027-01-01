You get two strings, `s` and `t`. No letter appears twice in `s`, and `t` has the same letters as `s`, in any order.

Each letter has one position in `s` and one position in `t`. Positions start at 0. The letter's gap is how far apart its two positions are, so it is never negative. A letter at the same position in both strings has a gap of 0.

<figure data-figure="question"></figure>

Add up the gaps of all the letters and return the total.

## Constraints

- `1 <= s.length <= 26`
- `s` contains only lowercase English letters, each at most once.
- `t` is a rearrangement of `s`.
