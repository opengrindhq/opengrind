## Pattern

Build one big number a piece at a time, and keep it small by taking the remainder after every piece.

## Key insight

Writing a new piece on the end does two things. It moves the running value left by the piece's width, which doubles it once for each place. Then it adds the piece into the empty places. The width is the number of binary digits in that piece, not in `n`. The remainder can be taken after every piece, because it only removes whole copies of `10^9 + 7`, and moving left keeps them whole.

## Questions that lead there

1. Show join and step through it. If you joined the pieces first, about how many digits would the string have for `n = 100,000`? What do we keep of them at the end?
2. The string so far is `1`, and the next piece is `10`. What did the string spell before, and what does it spell now?
3. How did the old digits change to make room? What does moving one place left do to a binary number? Show grow and step through it.
4. The next piece is `11`, then `100`. How many places does the running value move each time? What decides that: the piece, or `n`?
5. The running value keeps growing. If we keep only its remainder now, what happens to the part we removed when the next piece arrives? Show early and step through it.

## Traps

- **One width for every piece.** Ask: "How many binary digits does the number 2 take? How many places does your code give it?" Let them run `width-of-n-trap`, then show one-width.
- **A 32-bit running value.** Ask: "The string for 1 to 11 has 33 digits. What does a 32-bit integer keep of it?" Let them run `wrap-trap`.

## Prerequisites

- Writing whole numbers in binary, and what each place is worth.
- Remainders: what is left after taking out whole copies of a number.
- How large a 32-bit and a 64-bit integer can get.
