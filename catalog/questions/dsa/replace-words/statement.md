A root is a short word that longer words can be built from. For example, `helpful` starts with the root `help`.

You are given a list of roots, `dictionary`, and a string of words, `sentence`. Replace each word that starts with one or more of the roots by the shortest of those roots. A word that starts with none of them stays the same, and a word that is itself a root counts as starting with it.

<figure data-figure="question"></figure>

Return the new sentence, with its words in the same order and one space between them.

The same root may appear more than once in `dictionary`.

## Constraints

- `1 <= dictionary.length <= 1000`
- `1 <= dictionary[i].length <= 100`
- `dictionary[i]` contains only lowercase letters
- `1 <= sentence.length <= 10^6`
- `sentence` contains only lowercase letters and single spaces, with no space at either end
- `sentence` has between 1 and 1000 words, each 1 to 1000 letters long
