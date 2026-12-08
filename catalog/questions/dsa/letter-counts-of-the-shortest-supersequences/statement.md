You are given a list of words. Each word is exactly two lowercase letters, and no word appears twice.

A string contains a word when the word's two letters appear in that string in that order, with any other letters allowed in between. A shortest common supersequence is a string of the smallest possible length that contains every word.

Find all shortest common supersequences. Two of them that are rearrangements of each other count once. For each one kept, count how many times each letter from `a` to `z` appears, giving an array of 26 counts. Return these arrays in any order.

## Constraints

- `1 <= words.length <= 256`
- `words[i].length == 2`, using only lowercase letters
- At most 16 different letters appear across all the words
- All words are different
