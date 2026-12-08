## Build each reversed word one character at a time

Split the line at its spaces. For each word, start with an empty string and go through its characters, putting each new character at the front. When the word is done, the front-building has reversed it. Join the reversed words back together with single spaces.

This is correct and short. The trouble is the front: every time you add a character to the front, the whole string built so far is copied. For one word of n letters that is O(n^2) time in the worst case, which grows quickly for a single long word even though 50,000 characters is still manageable. The extra space is O(n).

## Swap from both ends of each word

Turn the line into a list of characters and walk it once. Keep the index where the current word starts. When the walk reaches a space, or the end of the line, the word just passed runs from that start to the index before the space. Reverse it in place: swap its first and last letters, then the next pair in, and so on until the two ends meet. Then start the next word after the space.

Each letter is moved at most once, so the time is O(n). The list is the only extra space, O(n).

## Walkthrough on example 3

The line is `ab-c 12 Z!`, which has 10 characters, at indexes 0 to 9.

- The first word is `ab-c`, at indexes 0 to 3. Swap index 0 with index 3: `a` and `c` trade places, giving `cb-a`. Swap index 1 with index 2: `b` and `-` trade places, giving `c-ba`.
- Index 4 is a space, so the next word starts at index 5.
- The second word is `12`, at indexes 5 and 6. One swap gives `21`.
- The last word is `Z!`, at indexes 8 and 9 of the line. One swap gives `!Z`. The end of the line closes the word.

The joined result is `c-ba 21 !Z`.
