You have two strings, `s` and `t`, of the same length. Replace letters of `s` until it is an anagram of `t`: the same letters, each as often, in any order.

A letter you keep costs nothing. Replacing a letter costs:
- 1 if one of the old and new letters is a vowel and the other is a consonant.
- 2 if both are vowels or both are consonants.

The vowels are `a`, `e`, `i`, `o` and `u`. Every other letter is a consonant.

Return the lowest total cost.

<figure data-figure="question"></figure>

## Constraints

- `1 <= s.length == t.length <= 10^5`
- `s` and `t` contain only lowercase English letters.
