Given a word, convert it to Pig Latin, preserving case, punctuation, and spacing, and return the converted string.

The input is one word, possibly with spaces or punctuation before or after it.

The rules:

- If the word starts with a vowel (a, e, i, o or u, in either case), add "way" to the end.
- Otherwise, move the letters in front of the first vowel to the end, then add "ay". If there is no vowel, move every letter to the end and add "ay".
- Y is not a vowel.
- Letters keep their own case when they move. The ending is always lowercase.
- Spaces and punctuation before the first letter and after the last letter stay where they are.

## Constraints

- `1 <= word.length <= 50`
- `word` contains at least one letter.
- The letters a-z and A-Z form one unbroken run. Other characters appear only before or after it.
