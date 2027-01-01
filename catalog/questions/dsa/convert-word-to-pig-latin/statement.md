Convert a word to Pig Latin and return the new string.

The input is one word. Spaces or punctuation may stand before and after its letters.

- If the first letter is a vowel, add "way" after the last letter.
- Otherwise, move the letters in front of the first vowel to the end, in the same order. Then add "ay". If there is no vowel, every letter moves, so the letters keep their order.

The vowels are a, e, i, o and u, small or capital. Y is not a vowel.

Each letter keeps its own case when it moves. The ending is always lowercase. Spaces and punctuation stay outside the letters, where they were.

<figure data-figure="question"></figure>

## Constraints

- `1 <= word.length <= 50`
- `word` contains at least one letter.
- The letters a-z and A-Z form one unbroken run. Other characters appear only before or after it.
