## Pattern

Go through the candidates in order, check each one fully, and stop at the first that passes.

## Key insight

A split fails only when one of its two parts has a zero digit. Every n has a zero-free split, so moving a up from 1 must reach one.

## Questions that lead there

1. Show `question`. Can you fill the two boxes? Which digit is not allowed?
2. If you pick a, what must b be?
3. For n = 909, take a = 1. What is b, and what is wrong with it?
4. That split failed. What is the smallest change that gives a new split with the same sum?
5. Show `next-split`, then step through it. Where is the zero each time?
6. Stop at a = 10. The other part, 899, is zero-free. Why does this split still fail?
7. How do you know that the search always finds something? Show `always-one`, then step through it.
8. Two digits from 1 to 9 can't add to 0 or 1. What can a column make instead?
9. Could one fixed split save the search? Show `fixed-splits`, then step through it.
10. What does it cost to check one split? How many splits are there at most?

## Traps

- **Always returning 1 and n - 1.** Ask: "What is n - 1 when n is 101?" Let them run `one-zero-tail`.
- **Cutting n in half.** Ask: "Are both halves of 20 zero-free?" Let them run `halves-trap`.
- **Reading only b.** Ask: "Can a have a zero digit too?" Let them run `nines-block`.
- **Reading only the last digit.** Ask: "Can a zero be in the middle of a number?" Let them run `middle-zero`.

## Prerequisites

- Reading the digits of a number, as text or with the remainder after dividing by 10.
- Adding two numbers on paper, with a carry.
