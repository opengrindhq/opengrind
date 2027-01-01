You are given a sentence `s` of lowercase words, with a single space between words.

An anagram of `s` is a sentence you get by reordering the letters inside each word. The words keep their places, so `ba dc` is an anagram of `ab cd`, but `cd ab` is not. Leaving every letter where it is counts too, so `s` is an anagram of itself.

<figure data-figure="question"></figure>

Return the number of different anagrams of `s`, modulo `10^9 + 7`.

## Constraints

- `1 <= s.length <= 10^5`
- `s` has only lowercase English letters and spaces.
- Words are separated by a single space, and `s` does not start or end with a space.
