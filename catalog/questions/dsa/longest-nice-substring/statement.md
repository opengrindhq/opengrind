You get a string `s` of English letters. A substring is a run of neighbouring letters taken from `s`; the whole string counts as one.

A substring is nice when every letter that appears in it appears there in both upper case and lower case. So `aAa` is nice, and `aAb` is not, because it has no `B`.

Return the longest nice substring. If several share the longest length, return the one that starts first. If there is none, return an empty string.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length <= 100`
- `s` contains only uppercase and lowercase English letters
