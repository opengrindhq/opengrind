Given a string `s`, count how many times each character appears in it. Leave spaces out: they are never counted.

Characters are case-sensitive, so `A` and `a` are counted separately. Put the characters in order of their character codes, so an uppercase letter comes before any lowercase letter, and digits come before letters.

Return one entry for each character that appears, in that order. Each entry is the character, then one space, then its count written in decimal. If the string holds nothing but spaces, return an empty list.

## Constraints

- `1 <= s.length <= 10^5`
- `s` holds only printable ASCII characters, codes 32 to 126, spaces included.
