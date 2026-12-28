You get a list of words and one result word. Each letter stands for one digit from 0 to 9. A letter is the same digit everywhere, and two different letters are never the same digit.

Put the digits in place of the letters, and every word becomes a number. Return `true` if some choice of digits makes the words add up to the result, and `false` if none does. The same word may appear more than once in the list. Add it each time.

A number with two or more digits can't start with 0. A one-letter word or result may be 0.

The picture below shows one puzzle and a choice of digits that works.

<figure data-figure="question"></figure>

## Constraints

- `2 <= words.length <= 5`
- `1 <= words[i].length, result.length <= 7`
- `words[i]` and `result` contain only uppercase English letters.
- At most 10 different letters appear across the words and the result.
