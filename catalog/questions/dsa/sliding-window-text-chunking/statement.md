Cut a text into chunks of a fixed length, where neighbouring chunks share some characters.

Given `text`, `size` and `overlap`, return the chunks in order. The first chunk starts at the first character. Each chunk takes `size` characters, except that the last chunk stops at the end of the text, so it may be shorter. The next chunk starts `size - overlap` characters after the current one, so each pair of neighbouring chunks shares `overlap` characters. Stop after the chunk that reaches the end of the text.

If the text is empty, return an empty list. If the text is not empty and no longer than `size`, return it as a single chunk.

## Constraints

- `0 <= text.length <= 10^5`
- `text` holds only lowercase letters and spaces
- `1 <= size <= 1000`
- `0 <= overlap` and `2 * overlap <= size`
