A list of words is sorted in an unknown alphabet. The alphabet uses the first `k` lowercase letters, `a` being the first. Each word is written with these letters, and the list is sorted by the alien order: compare two words letter by letter, and the first letter that differs decides. If one word is the start of the other, the shorter one comes first.

Find one order of the `k` letters that makes the list sorted. Return the letters in that order as a string, with each letter exactly once. Any order that works is accepted.

If no order can make the list sorted, return an empty string. This happens when the letters demand a loop, or when a word comes after a shorter word that it starts with.

## Constraints

- `1 <= words.length <= 300`
- `1 <= k <= 26`
- `1 <= words[i].length <= 50`
- Every letter in every word is one of the first `k` lowercase letters.
