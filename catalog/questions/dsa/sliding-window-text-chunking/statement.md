Cut a text into chunks of a fixed length, where neighbouring chunks share some characters.

Given a string `text` and two integers `size` and `overlap`, return the chunks in order:

- The first chunk starts at the first character.
- Each chunk takes `size` characters. The last one stops at the end of the text, so it may be shorter.
- Each chunk after the first starts `size - overlap` characters after the start of the one before. So it repeats that chunk's last `overlap` characters.
- Stop after the first chunk that reaches the end of the text.

<figure data-figure="question"></figure>

A space counts as a character. If the text is empty, return an empty list.

## Constraints

- `0 <= text.length <= 10^5`
- `text` holds only lowercase letters and spaces
- `1 <= size <= 1000`
- `0 <= overlap` and `2 * overlap <= size`
