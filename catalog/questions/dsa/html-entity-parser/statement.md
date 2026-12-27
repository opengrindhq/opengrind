A text may hold HTML entities. An entity is a short code that stands for one character. In this question there are six:

- `&quot;` stands for a double quote, `"`.
- `&apos;` stands for an apostrophe, `'`.
- `&amp;` stands for an ampersand, `&`.
- `&gt;` stands for a greater-than sign, `>`.
- `&lt;` stands for a less-than sign, `<`.
- `&frasl;` stands for a slash, `/`.

Given a string `text`, replace each of these codes with its character and return the new string.

<figure data-figure="question"></figure>

- Everything else stays as it is, including codes that are not on the list, such as `&copy;`.
- A code must match exactly: small letters, with the semicolon at the end. `&AMP;` and `&amp` are plain text.
- Each code is replaced once. A character that comes from a replacement is never part of another code, so `&amp;quot;` becomes `&quot;` and not `"`.

## Constraints

- `1 <= text.length <= 10^5`
- The numeric value of every character in `text` is from 0 to 255.
