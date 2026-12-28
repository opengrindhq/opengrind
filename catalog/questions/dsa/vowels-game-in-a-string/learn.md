## Pattern

A two-player game decided by parity: what matters is whether the number of vowels left is odd or even.

## Key insight

If Alice leaves an odd number of vowels, Bob can never clear the board, because he only deletes an even number. An odd number is still left on her next turn, and then she may delete everything. So a single vowel anywhere is enough for her to win.

## Questions that lead there

1. Show `question`. Which pieces may Alice delete, and which may Bob delete? What about a piece with no vowels?
2. When has a player lost? How would you find the winner with no cleverness at all? Show `every-game`, then step through it.
3. In that tree, Alice made one bad move. How many vowels did it leave, and what did Bob do next?
4. How many ways could the game go on 100,000 letters?
5. The string has no vowels. What can Alice delete?
6. The string has an odd number of vowels. What is her best first move?
7. The string has two vowels. Alice makes any legal move. Is the number left odd or even? And after Bob's move? Show `count-left`, then step through it.
8. So what does the answer depend on? Show `find-one`, then step through it.
9. When can the scan answer false? Show `find-none`, then step through it.

## Traps

- **Alice wins only when the count is odd.** Ask what she can delete from two vowels, and what Bob can do next. Let them run `two-same-vowels`.
- **Answering false at the first consonant.** One consonant says nothing about the rest. Let them run `one-vowel-inside`.
- **Counting y as a vowel.** Only five letters count here. Let them run `no-vowels-word`.
- **Giving Bob no move on a piece without vowels.** Zero is even, so he may delete it. Ask what happens if Alice leaves a lone consonant.
- **Playing the game out.** It is right but far too slow. Let them run `big-consonants`.

## Prerequisites

- Odd and even numbers, and what taking one from the other leaves.
- Reading a string one letter at a time.
