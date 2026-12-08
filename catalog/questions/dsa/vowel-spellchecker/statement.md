Build a spellchecker. You are given a list of words, `wordlist`, and a list of query words, `queries`. For each query, return the one word from `wordlist` that the spellchecker picks for it.

A query is checked against the word list in three stages. The first stage that finds a word decides the answer.

1. Exact match. A word matches when it is the same text as the query, letter case included.
2. Capitalization match. A word matches when it is the same text as the query once letter case is ignored. Return the first such word in the list, written exactly as it appears there.
3. Vowel match. Two words match on vowels when they have the same length and the same consonants in the same places, ignoring letter case. The vowels are `a`, `e`, `i`, `o` and `u`, and any vowel may stand in for any other vowel. The letter `y` is a consonant. Return the first such word in the list, written exactly as it appears there.

If no stage finds a word, the answer for that query is the empty string.

Return one answer for each query, in the same order as the queries.

## Constraints
- 1 <= `wordlist.length` <= 5000
- 1 <= `queries.length` <= 5000
- 1 <= the length of every word and every query <= 7
- Words and queries contain only English letters, upper or lower case.
