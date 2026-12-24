## Pattern

Split the string, count the pieces, then check each piece on its own.

## Key insight

Count the pieces before looking inside them, and keep empty pieces in the count. After that, each piece is a small check of its own, and one broken rule rules out that kind of address.

## Questions that lead there

1. Show `question`. How many pieces does each kind of address have, and what sits between them?
2. The string is 1.2.3.4 with one more dot at the end. How many pieces is that? What is in the last one?
3. What goes wrong if your code throws that last piece away? Show `lost-piece`, then step through it.
4. Once there are four parts, what must be true of each one? Show `four-parts`, then step through it.
5. Why does the part 0 pass, even though it starts with a zero?
6. Now the last part is 04. Which of the three rules does it break, and which does it keep? Show `broken-part`, then step through it.
7. An IPv6 group has different rules. Why is 2001 fine as a group, but not as an IPv4 part?
8. Is it enough to check how long each group is? Show `not-hex`, then step through it.
9. Can one string be both kinds of address? What rules that out?

## Traps

- **Allowing extra zeros.** The value of 00 is in range, but the part is not valid. Let them run `leading-zero-trap`.
- **Checking only the length of a group.** A letter past f has a fine length and is still wrong. Let them run `bad-hex-trap`.
- **Losing the empty piece at the end.** Some languages' split drops it, so five pieces look like four. Let them run `trailing-dot`.
- **Turning a part into a number too soon.** An empty part has no number, so converting it first crashes, or gives 0 in JavaScript. Ask what to check first. Let them run `empty-ipv4-part`.

## Prerequisites

- Splitting a string at a character.
- Checking whether a character is in a set, and turning digits into a number.
