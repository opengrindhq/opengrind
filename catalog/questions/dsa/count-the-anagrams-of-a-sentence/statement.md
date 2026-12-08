You are given a sentence `s` made of lowercase words separated by single spaces. The sentence does not start or end with a space.

Another sentence `t` is an anagram of `s` when both have the same number of words, and each word of `t` is a rearrangement of the word in the same place in `s`. For example, `ba dc` is an anagram of `ab cd`, but `cd ab` is not.

Return the number of different anagrams of `s`, modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` has only lowercase English letters and spaces.
- Words are separated by a single space, and `s` does not start or end with a space.
