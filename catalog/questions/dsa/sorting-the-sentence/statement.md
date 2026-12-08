A shuffled sentence has lost its word order. Each word ends with a digit from 1 to 9, and that digit is the word's position in the original sentence, counting from 1. Every position from 1 up to the number of words appears exactly once. Each word has at least one letter before its digit.

Given the shuffled sentence `s`, put the words back in their original order, remove the digits, and return the sentence with a single space between words.

The letters in each word keep their case. Only the digits decide the order.

## Constraints

- `2 <= s.length <= 200`
- `s` contains uppercase and lowercase English letters, digits from `1` to `9`, and spaces.
- `s` has between 1 and 9 words, separated by single spaces.
- `s` has no leading or trailing spaces.
