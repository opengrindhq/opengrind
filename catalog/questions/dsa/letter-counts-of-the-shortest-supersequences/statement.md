You are given a list of words. Each word is exactly two lowercase letters, and no word appears twice. The two letters of a word can be the same.

A string contains a word when the word's two letters appear in it in that order, with any letters allowed in between. So `cabc` contains `ab`, `bc` and `ca`. The word `aa` needs two separate copies of `a`.

Look at all the shortest strings that contain every word. Two strings that are rearrangements of each other count as one. For each one kept, count how many times each letter from `a` to `z` appears, as an array of 26 integers.

Return these arrays in any order.

<figure data-figure="question"></figure>

## Constraints

- `1 <= words.length <= 256`
- `words[i].length == 2`, using only lowercase letters
- At most 16 different letters appear across all the words
- All words are different
