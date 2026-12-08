You are given a word and a list of element symbols. Each symbol is one or two letters long, and no symbol appears twice in the list. Count the ways the word can be built by concatenating symbols from the list. A symbol may be used any number of times. Two ways are different if the sequence of pieces differs. Matching is case-sensitive, so `Co` and `CO` are not the same symbol.

Return that count modulo 1000000007.

## Constraints

- `1 <= word.length <= 5000`
- `1 <= symbols.length <= 118`
- Each symbol is one or two letters, and the symbols are distinct.
- `word` contains only letters.
