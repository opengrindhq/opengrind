## Pattern

Count independent yes-or-no choices instead of listing results. The doublings are then multiplied with fast exponentiation, also called repeated squaring.

## Key insight

A result depends only on which windows are flipped an odd number of times. Going left to right, a window is the last one that can change its own first letter. So flipping it or not always gives two different strings, and every window doubles the count.

## Questions that lead there

1. Show `question`. What happens if you flip the same window twice?
2. Does the order of two flips matter? So what do you really choose for each window?
3. How would you find every reachable string with no cleverness at all? Show `search`, then step through it.
4. How many flips in `search` gave a string we already had? How large can the set get when k is 1?
5. Go through the windows from left to right. After the first window, which later window can still change letter 0?
6. So if two results differ in letter 0, can they become equal later?
7. Show `doubling`, then step through it. Why do the two strings in a row differ? Why do strings in different rows differ?
8. By how much does each window grow the list? Do the letters of `s` matter?
9. How many windows of length k fit in n letters? Try it for `k = n`.
10. Now there are nine 2s to multiply. If you work out one 2 × 2, which other products do you know? Show `squaring`, then step through it.
11. What happens to a factor with no partner? How many rounds do 100,000 factors take?

## Traps

- **Missing the last window.** Ask: "How many windows fit when k is the whole length?" Using n - k gives 1 there. Let them run `example-2`.
- **Counting letters instead of windows.** Ask: "Can you flip one letter alone when k is 2?" Two to the power n gives 16, not 8. Let them run `example-1`.
- **Forgetting the remainder.** Ask: "How many windows does it take to pass the modulus?" Let them run `modulo-wrap`.
- **Taking the remainder only at the end.** In a fixed-size integer the count overflows long before that. Ask: "How large is the count after 64 doublings?" Let them run `ones-row`.
- **Building the strings.** The answer is right, but the list is far too long. Let them run `alternating-row`.

## Prerequisites

- Substrings of a fixed length, and how many fit in a string.
- Why independent choices multiply.
- The remainder of a division, and taking it after each multiplication.
