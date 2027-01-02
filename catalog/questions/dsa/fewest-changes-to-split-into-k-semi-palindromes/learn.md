## Pattern

Cut a string into exactly k parts at the lowest total cost: first the price of every part, then the best place for the last part to start.

## Key insight

A piece's price depends only on where it starts and ends. Once the start of the last piece is chosen, the letters before it are the same question on a shorter prefix, with one piece fewer. Both answers can be saved and reused.

## Questions that lead there

1. Show `question`. Forget the cuts for now. Which pieces can never become semi-palindromes?
2. Take the piece `abccab` and d = 2. Which letters are in each group? What if you write the piece in rows of two?
3. Show `piece-price`, then step through it. Which letters must be equal? Can one change ever fix two pairs?
4. Which d do we keep for this piece, and why is one enough?
5. How would you find the best cut with no cleverness at all? Show `cut-tree`, then step through it.
6. Now cut `aabcbde` into three. Start with `aa`, `bcb`, or with `aab`, `cb`. What is left each time? Which two numbers describe a box?
7. Look only at the last piece of a cut. Once you know where it starts, what is left to decide?
8. Show `last-piece`, then step through it. Which box of the finished row goes with this start?
9. Why does the price grid say ∞ for a single letter, and not 0?
10. This string costs 1 change in two pieces. Must three pieces cost less?

## Traps

- **Letting a single letter be a piece for free.** Ask which d a piece of length 1 could use. Let them run `abcd-single-letters`, which gives 1 instead of 2.
- **Checking only for a plain palindrome.** That is d = 1 alone. Let them run `abccab-one-piece`, which gives 2 instead of 0.
- **Allowing d equal to the piece's length.** Each group is then one letter, so every piece looks free. Let them run `two-letters`, which gives 0 instead of 1.
- **Counting each pair from both ends.** Comparing every row with its mirror row sees each pair twice. Let them run `abcdefgh-one-piece`, which gives 8 instead of 4.
- **Cutting off the cheapest first piece each time.** The rest may then be costly. Let them run `zzzbbbzz-three`, which gives 3 instead of 0 when a tie takes the shorter piece.
- **Allowing fewer than k pieces.** The best over all rows does this. Let them run `abab-two`, which gives 0 instead of 2.

## Prerequisites

- What a palindrome is, and checking one from both ends inward.
- Divisors of a number, and the remainder operator.
- Reading and filling a grid with two indices.
- Recursion that solves the rest of a string.
