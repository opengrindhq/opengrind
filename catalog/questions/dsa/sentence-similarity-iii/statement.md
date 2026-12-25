You are given two sentences, `sentence1` and `sentence2`. Each is one or more words separated by single spaces.

Two sentences are similar when you can put one run of words, side by side, into one of them and get the other. The run can go before the first word, after the last word, or between two words. It can be empty, so two equal sentences are similar.

<figure data-figure="question"></figure>

Only whole words can be added: an added word can't be joined to a word already there. Upper and lower case are different, so `Red` and `red` are two different words.

Return `true` if the two sentences are similar, and `false` otherwise.

## Constraints

- `1 <= sentence1.length, sentence2.length <= 100`
- `sentence1` and `sentence2` use only uppercase and lowercase English letters and spaces.
- The words in each sentence are separated by a single space, with no space at the start or the end.
