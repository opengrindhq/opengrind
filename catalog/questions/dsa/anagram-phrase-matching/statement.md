You get a list of words and a list of phrases. Each phrase is itself a list of words.

Two words are anagrams when they use the same letters, each the same number of times. A word is an anagram of itself.

To build a phrase, choose one entry of `words` for each of its words. The entry must be an anagram of that phrase word.

- Entries are told apart by position. A word that appears three times in `words` gives three separate choices.
- One entry may be used for more than one phrase word.
- If a phrase word has no anagram in `words`, that phrase can be built in 0 ways.

<figure data-figure="question"></figure>

Two ways to build a phrase are different when at least one of its words uses a different entry. Add up the number of ways over all the phrases, and return the total modulo `1000000007`.

## Constraints

- `1 <= words.length <= 10^5`
- `1 <= phrases.length <= 10^4`
- Every phrase has 1 to 10 words.
- Every word in `words` and in `phrases` has 1 to 10 lowercase English letters.
