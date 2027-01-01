You are given a list `strings` of distinct names. Count the triples of names that follow both rules:

- Each name in the triple begins with one of the letters c, a, k, e or s.
- The three names begin with three different letters.

<figure data-figure="question"></figure>

A triple is a set of three names, so the same three in another order are still one triple. Only the first letter of a name matters. An empty name has no first letter, so it is never in a counted triple.

Return the number of triples, or 0 if there are none.

## Constraints

- `1 <= strings.length <= 10^4`
- `0 <= strings[i].length <= 10`
- All names are distinct, so at most one of them is empty.
- Names use only lowercase letters.
