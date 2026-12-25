The words of a sentence have been shuffled. Before that, each word had its position written at its end, as a digit from 1 to 9. The first word got `1`, the second got `2`, and so on.

Given the shuffled sentence `s`, put the words back in their original order and remove the digits. Return the sentence with one space between words.

<figure data-figure="question"></figure>

Every position from 1 up to the number of words appears exactly once. The letters keep their case. Two words may have the same letters, with different digits.

## Constraints

- `2 <= s.length <= 200`
- `s` contains only uppercase and lowercase English letters, digits from `1` to `9`, and spaces.
- `s` has between 1 and 9 words, separated by single spaces.
- Each word is one or more letters followed by exactly one digit.
- `s` has no leading or trailing spaces.
