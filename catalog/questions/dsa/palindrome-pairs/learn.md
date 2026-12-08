## Pattern

Cut each word in every place and look for a partner that makes the joined pair mirror itself.

## Key insight

Each palindrome pair splits at some point where one side is already a palindrome. The partner is then the reverse of the other side, so you can find it by spelling, not by comparing whole words.

## Questions that lead there

1. How many pairs of words is it for 5,000 words? What does each check cost?
2. Take a joined pair that reads the same both ways. Where could you cut it so that one side is a palindrome?
3. If the right side is a palindrome, what must the left word look like?
4. Can you find a word from its spelling, rather than by comparing it with every word?
5. What does a word do when it is paired with its own reverse?

## Traps

- **Checking only one side of each cut.** Ask which word is second when the pair is longer on the left. Let them run `mirror-only-trap`.
- **Pairing a word with itself.** Ask whether a palindrome word can pair with itself. Let them run `lone-palindrome`.
- **Forgetting the empty word.** Ask what an empty word does when joined with a palindrome. Let them run `empty-and-letter`.

## Prerequisites

- Strings, slicing and reversing them.
- Looking up a value by its key in a map.
