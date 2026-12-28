A spellchecker gets a list of words, `wordlist`, and a list of queries, `queries`. For each query, find the word that the spellchecker picks from `wordlist`.

Try these three rules in order. The first rule that finds a word decides the answer.

1. **Same text.** The word is exactly the query, letter case included.
2. **Same text, ignoring case.** The word and the query differ at most in which letters are capitals.
3. **Same text, ignoring case and vowels.** The two have the same length, and every place holds either the same letter or a vowel in both, ignoring case. The vowels are `a`, `e`, `i`, `o` and `u`. The letter `y` is a consonant.

When several words fit the same rule, pick the one that comes first in `wordlist`. Return it as it is written there. If no rule finds a word, the answer is the empty string.

<figure data-figure="question"></figure>

Return one answer for each query, in the order of `queries`.

## Constraints
- 1 <= `wordlist.length` <= 5000
- 1 <= `queries.length` <= 5000
- 1 <= the length of every word and every query <= 7
- Words and queries contain only English letters, upper or lower case. A word may appear more than once.
