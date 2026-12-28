You are given a word and a list of element symbols. Build the whole word by joining symbols from the list, one after another. A symbol may be used any number of times, and some may not be used at all.

Count the different ways to do it. Two ways are different when their lists of pieces, read from left to right, are different. Upper and lower case matter: `Co` and `CO` are not the same symbol.

<figure data-figure="question"></figure>

The count can be very large, so return it modulo 1000000007. If the word can't be built, return 0.

## Constraints

- `1 <= word.length <= 5000`
- `1 <= symbols.length <= 118`
- Each symbol is one to three letters long, and most have one or two.
- All symbols in the list are different.
- `word` and the symbols use only English letters, upper or lower case.
