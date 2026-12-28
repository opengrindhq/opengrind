Every lowercase letter has a cost. If a letter is listed in `chars`, its cost is in `vals`: the letter `chars[i]` costs `vals[i]`, which can be negative. Any other letter costs its place in the alphabet: `a` costs 1, `b` costs 2, and so on up to `z`, which costs 26.

<figure data-figure="question"></figure>

A piece of `s` is a run of letters that sit next to each other in `s`. It costs the sum of its letters' costs. The empty piece is allowed and costs 0.

Return the highest cost of any piece of `s`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
- `1 <= chars.length <= 26`
- `chars` contains distinct lowercase English letters.
- `vals.length == chars.length`
- `-1000 <= vals[i] <= 1000`
