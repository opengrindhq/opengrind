Given a string `s`, count how many times each character appears in it. Spaces are never counted.

<figure data-figure="question"></figure>

Capitals and small letters are different characters, so `A` and `a` are counted separately.

Return a list with one entry for each character that appears: the character, one space, then its count, such as `l 3`. List the entries in order of character code, lowest first. Digits come before capital letters, and capitals before small letters.

If the string holds only spaces, return an empty list.

## Constraints

- `1 <= s.length <= 10^5`
- `s` holds only printable ASCII characters, codes 32 to 126. Code 32 is the space.
