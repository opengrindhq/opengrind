A root is a short lowercase word. A longer word can be built from a root by adding letters after it. For example, the root `help` with the ending `ful` gives `helpful`.

You get a list of roots, `dictionary`, and a `sentence` of words. Replace every word in the sentence that starts with at least one root by the shortest root that it starts with. A word that starts with no root stays the same.

Return the new sentence. Words are separated by single spaces.

## Constraints

- `1 <= dictionary.length <= 1000`
- `1 <= dictionary[i].length <= 100`
- `dictionary[i]` contains only lowercase letters
- `1 <= sentence.length <= 10^6`
- `sentence` contains only lowercase letters and single spaces, with no space at either end
- `sentence` has between 1 and 1000 words, each 1 to 1000 letters long
