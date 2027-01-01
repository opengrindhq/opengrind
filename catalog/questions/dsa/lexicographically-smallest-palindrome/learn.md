## Pattern

Two pointers from opposite ends, where each step settles one pair of mirrored letters for good.

## Key insight

A pair that differs needs exactly one change, and only its own two letters cost that little. So take the smaller one. No other pair is affected.

## Questions that lead there

1. Show `question`. Which letters must be equal for this string to be a palindrome?
2. Does changing one letter ever help two pairs at once?
3. With no cleverness at all, how would you find the best letter for one pair? Show `every-letter`, then step through it.
4. Why is nearly every number a 2? Which letters have smaller ones?
5. A pair holds two different letters. What is the fewest changes it needs, and which letters reach that?
6. Two letters cost the same. Which one do you keep, and why?
7. What does a pair need when its letters already match?
8. So what is left to do at each pair? Show `pair-walk`, then step through it.
9. What if you always kept the left letter instead? Show `keep-left`, then step through it.
10. What happens when `i` and `j` meet on one letter? What happens when the length is even?

## Traps

- **Always keeping the left letter.** Ask: "Which letter of the pair is smaller?" Let them run `reversed-pair`.
- **Turning a pair into two a's.** Ask how many changes that pair now costs. Let them run `falling`.
- **Stopping one pair early.** Ask which pair is the last one when the length is even. Let them run `mixed-pairs`.

## Prerequisites

- Reading a string from both ends with two indices.
- Comparing letters by their place in the alphabet.
