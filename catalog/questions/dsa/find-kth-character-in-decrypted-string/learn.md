## Pattern

Work out how many characters each piece stands for, skip whole pieces without writing them, then use a remainder inside the piece that holds position k.

## Key insight

A piece's length is its number of letters times its count, so we know where it ends without writing it. Every copy in a piece is the same. So take full copies out of the piece's characters before position k, and what is left over names the letter.

## Questions that lead there

1. Show `question`. What does each piece stand for, and what is asked?
2. What is the simplest way to find that character? Show `expand`, then step through it.
3. How long can the decrypted string get? What happens to this approach then?
4. Can you tell how long a piece is without writing it?
5. If a piece ends before position k, do its letters matter? What must you remember about it?
6. Now take one piece, `xyz2`, with 2 characters before it. How many characters of the piece come before each position? Show `copies` up to its second grid.
7. What do the positions under the same letter share? Show the third grid.
8. Put both steps together. Show `walk`, then step through it.
9. What if position k is the last position of a piece? Try `mn1o2p1` with k equal to 4.

## Traps

- **Forgetting where the piece starts.** Ask: "Which of these characters belong to the piece?" Let them run `block-offset-trap`, then show the picture that counts from the front of the whole string.
- **Reading one digit of the count.** Ask: "How many digits can one count have?" Let them run `two-digit-count`, then show the picture that reads one digit.
- **Going past a piece that ends exactly at k.** Ask: "Does its last position belong to this piece?" Let them run `example-3`.
- **Positions in 32 bits.** Ask: "How large can k get?" In C++ and Java, let them run `huge-count`.

## Prerequisites

- Reading a string by index, and turning digits into a number.
- What a remainder is.
