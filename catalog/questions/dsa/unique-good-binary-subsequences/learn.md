## Pattern

Dynamic programming over a string, with one count for each possible last bit.

## Key insight

Put the new bit on the end of every string so far. If the bit is a 1, add it by itself too. That makes every string ending in that bit, the old ones too. So the total replaces the bit's old count.

## Questions that lead there

1. Show `question`. Two rows spell the same string. How many times does it count?
2. A string starts with 0. Can anything you add to it make it good? So which bit may start a string?
3. How would you list every good string, one bit at a time? Show `collect`, then step through it.
4. Why is the single 0 kept apart from the other strings?
5. How big can that set get for 100,000 bits?
6. Go back to the last two steps of `collect`. What does each orange string end in?
7. Show `last-bits`, then step through it. What does the new row hold that the old one held?
8. So what can you do with the old row, and how many rows are ever left?
9. Can one string be in both rows that are left?
10. Do you need the strings in a row, or something smaller? Show `counts`, then step through it.
11. Why does a 1 add one more, when a 0 doesn't?

## Traps

- **Adding the total to the old count.** Ask: "Where were the old strings already counted?" Let them run `ones-run`.
- **Counting every pick.** Each way of keeping bits is not a new string. Ask how many ways there are to spell a single 1. Let them run `ones-run`.
- **Letting a 0 start a string.** Adding one for a 0 as well as for a 1 lets in strings like 00 and 01. Let them run `only-zeros`.
- **Forgetting the single 0.** Ask which good string doesn't start with a 1. Let them run `lone-zero`.
- **Always adding the single 0.** Ask whether the input has a zero at all. Let them run `lone-one`.
- **Adding one for every zero.** The single 0 is one string, however many zeros can spell it. Let them run `only-zeros`.
- **No modulus.** Ask how big the counts get when 0 and 1 take turns for 100,000 bits. Let them run `alternating-long`.

## Prerequisites

- Sets, and why a set keeps one copy.
- Subsequences: deleting characters and keeping the order.
- Working modulo a number while adding.
