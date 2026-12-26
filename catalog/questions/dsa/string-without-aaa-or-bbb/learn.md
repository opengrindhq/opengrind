## Pattern

A greedy choice at each step: use the bigger pile, and make it wait only when its letter is already there twice in a row.

## Key insight

Only the last two letters can block the next one. While one pile is ahead, the other letter goes in only after a full pair, so the lead closes two for one. When the bigger pile has to wait, a valid input still has a copy of the other letter to split the pair.

## Questions that lead there

1. Show `question`. Which of the two letters will be harder to use up, and why?
2. What if we use the bigger pile every time? Show `bigger-only`, then step through it. What did this rule never look at?
3. How far back in the string do you need to look before placing the next letter?
4. When the bigger pile has to wait, what goes in? Show `look-back`, then step through it. How long does the pile wait?
5. Why compare the piles at all? Could the letters just take turns? Show `one-each`, then step through it. What happens to b's lead?
6. How many b's does our rule place for each a while b is ahead? Show `two-for-one`, then step through it and watch the lead.
7. The rule would be stuck if b had to wait and no a was left. Show `no-place-left`, then step through it. How many b's would there have to be?
8. Why can't a valid input have that many?

## Traps

- **Never looking at the last two letters.** Ask what the third letter is when a has 4 copies and b has 2. Let them run `ignored-run-trap`.
- **Taking turns, then adding the rest.** Ask how far b is ahead after each turn. Let them run `alternate-trap`.
- **Looking at the last letter only.** Ask whether two in a row are allowed. Let them run `example-2`.

## Prerequisites

- Keeping a count for each letter.
- Building a string by adding letters at the end.
- Looking at the last two letters of a string.
