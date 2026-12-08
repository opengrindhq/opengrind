A text may contain HTML entities. An entity is a short code that stands for one special character. This parser knows six of them:

- `&quot;` stands for a double quote, `"`.
- `&apos;` stands for an apostrophe, `'`.
- `&amp;` stands for an ampersand, `&`.
- `&gt;` stands for a greater-than sign, `>`.
- `&lt;` stands for a less-than sign, `<`.
- `&frasl;` stands for a slash, `/`.

Replace every one of these codes in `text` with the character it stands for, and return the new string. Any other text stays exactly as it is. That includes codes that are not on the list, and a code that is missing its semicolon. Decoding happens in a single pass: a character that a replacement produces is never read as the start of another code.

## Constraints

- `1 <= text.length <= 10^5`
- Every character in `text` has a code from 0 to 255.
