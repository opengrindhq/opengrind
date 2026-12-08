Given a list `strings` holding `N` distinct words made of lowercase letters, count the groups of three words that satisfy both rules below.

Rule one: the first letter of each picked word is one of c, a, k, e or s.
Rule two: the three picked words begin with three different letters.

A group is a set, so the same three words in another order form the same group. An empty word has no first letter and never qualifies. Return the total number of qualifying groups as an exact integer.

## Constraints

- `1 <= N <= 10^4`, where `N` is the length of `strings`
- `0 <= len(strings[i]) <= 10`
- All words are distinct.
- Words use only lowercase letters.
