## Pattern

Greedy grouping from the left: clean the string first, then let the number of digits left decide the size of the next block.

## Key insight

A block of three is safe while more than four digits are left, because at least two stay behind. With exactly four left, take two and two.

## Questions that lead there

1. Show `question`. Which characters of the number still matter for the answer?
2. With only the digits in hand, how would you start making blocks?
3. If five digits are left and you take three, how many stay behind? Is that allowed?
4. And if four are left and you take three? Show `lone-digit`, then step through it.
5. What are the ways to split four digits with no digit alone?
6. So when do you stop taking threes, and what can be left then? Show `cut-front`, then step through it.
7. Look at the row of uncut digits after each cut. What is being copied, and why?
8. How could you know how many digits are left without making the string shorter?
9. Show `move-start`, then step through it. What decides the size of each block?
10. What happens on a number with only three digits, or only two?

## Traps

- **Cutting threes until three or fewer are left.** Four digits become three and one. Ask how many digits the last block holds. Let them run `four-digits-trap`.
- **Keeping the spaces and dashes.** Blocks cut from the raw string have the wrong digits in them. Let them run `example-1`.
- **Taking pairs too early.** A version that takes two whenever four or more are left splits the front too. Ask when three is safe. Let them run `five-digits`.
- **Turning the digits into a number.** A zero at the start of a block disappears. Let them run `example-4`, where one block is `01`.

## Prerequisites

- Reading a string one character at a time.
- Taking part of a string, and joining a list of strings with a separator.
