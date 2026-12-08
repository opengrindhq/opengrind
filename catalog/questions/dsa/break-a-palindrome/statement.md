You are given a word made only of lowercase letters that reads the same forwards and backwards. Change exactly one of its letters to another lowercase letter, so that the word no longer reads the same both ways. Among all such changes, choose the one whose result comes first in alphabetical order.

Return that new word. If no single change can stop the word from reading the same both ways, return an empty string.

When comparing two words of the same length, look at the first place where they differ. The word with the smaller letter there comes first. For instance, `dog` comes before `dot`.

## Constraints

- `1 <= palindrome.length <= 1000`
- `palindrome` reads the same forwards and backwards and uses only lowercase English letters.
