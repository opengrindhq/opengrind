## Pattern

Counting by cases: fix the number every letter must share, then multiply independent choices.

## Key insight

Once the common count `f` is fixed, each letter either stays out or keeps exactly `f` of its copies. The letters choose independently, so their numbers of choices multiply. One result for each `f` is the empty pick.

## Questions that lead there

1. Show `question`. Is `aab` a good subsequence of this string? Is `ab`? What makes the difference?
2. How would you count them with no cleverness at all? Show `every-pick`, then step through it.
3. Two steps of that picture spell `a`. Why do both count?
4. How many picks are there for 30 letters? Is there something all the letters of a good pick share?
5. Say every letter used must appear exactly twice. What can `b` do in `aaabb`? What can `a` do? Show `one-count`, one stage at a time.
6. Does the choice for `a` limit the choice for `b`? So how many picks are there together?
7. Which cell of that grid must not count?
8. Now do it for every `f`. Show `all-counts`, then step through it. Where should `f` stop?
9. At `f = 3`, what can `b` still do?
10. How do you get "c choose f" modulo a prime without working it out from scratch each time?

## Traps

- **Stopping f at the rarest letter's count.** Ask: "Can aa be a pick of aab?" Let them run `aab-trap`.
- **Taking away one empty pick in total.** There is one for each common count. On `example-1` this gives 12, not 11.
- **Counting texts, not positions.** `example-3` has 3 different texts but 7 good subsequences.
- **Forgetting that a letter may stay out.** Without the extra 1, `example-2` gives 1, not 7.
- **Dividing remainders.** Ask whether a quotient survives when both parts are reduced modulo 10^9 + 7. Let them run `all-same-letter`.

## Prerequisites

- Counting letters in a string.
- "c choose f", the number of ways to keep `f` things out of `c`.
- Arithmetic modulo a prime, and the modular inverse.
