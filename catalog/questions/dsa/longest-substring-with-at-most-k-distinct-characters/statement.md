You are given a string `s` and an integer `k`. Find the longest substring of `s` that has at most `k` different characters, and return its length.

A substring is a run of characters that sit next to each other in `s`. Upper and lower case count as different characters, so `A` and `a` are two. A space is a character too.

<figure data-figure="question"></figure>

`k` may be larger than the number of different characters in `s`. The answer is then the length of all of `s`.

## Constraints

- `1 <= s.length <= 10^5`
- `1 <= k <= 26`
- `s` holds letters, digits and spaces.
