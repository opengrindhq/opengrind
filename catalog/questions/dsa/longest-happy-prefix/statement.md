A *prefix* of a string is a run of letters from its start. A *suffix* is a run of letters that reaches its end. A *happy prefix* is a prefix that is also a suffix. It can't be empty, and it can't be the whole string. The two copies may overlap: in `aaaa`, the prefix `aaa` is happy.

Given a string `s`, return its longest happy prefix. If there is none, return the empty string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 10^5`
- `s` contains only lowercase English letters.
