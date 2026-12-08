You get a list of words and one result word. Every letter stands for one digit from 0 to 9. The same letter always stands for the same digit, and two different letters never stand for the same digit.

Read each word as a whole number, with each letter replaced by its digit. The puzzle is solvable when some choice of digits makes the words add up to the result number.

A number with two or more digits cannot start with 0. A one-letter word or result may be 0.

Return `true` if the puzzle is solvable, otherwise return `false`.

## Constraints

- `2 <= words.length <= 5`
- `1 <= words[i].length, result.length <= 7`
- `words[i]` and `result` contain only uppercase English letters.
- At most 10 different letters appear across the words and the result.
