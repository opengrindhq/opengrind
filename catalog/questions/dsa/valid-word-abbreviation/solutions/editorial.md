## Walk the word and the abbreviation together

Keep two positions: one in the word and one in the abbreviation. Read the abbreviation from left to right.

When the abbreviation shows a letter, the word must have that same letter at the current spot. If it does not, the answer is no. Otherwise, move both positions forward by one.

When the abbreviation shows digits, read the whole run as one number, even when it has several digits. A number that starts with zero is not allowed, so answer no at once. Otherwise, move the word position forward by that number. Digits that sit next to each other are one number, so two skips never touch.

At the end, the word position must sit exactly at the end of the word. A skip that runs past the end leaves it beyond the word, so the answer is no.

Walk-through with `internship` and `i8p`. The first character `i` matches the word's first letter, so both positions move on. The number `8` moves the word position from 1 to 9. The final `p` matches the letter at position 9, which is the last letter of the word. Both positions now sit at the end, so the answer is yes.

Each character of the abbreviation is read once and the word is read at most once. The time is `O(n + m)` for a word of length `n` and an abbreviation of length `m`. The space is `O(1)`.
