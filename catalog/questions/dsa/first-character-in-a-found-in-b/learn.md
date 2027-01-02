## Pattern

Read one string once to remember what it contains, then scan the other and look each letter up.

## Key insight

Each letter of `a` needs only a yes or no: does `b` have it? Put the letters of `b` in a hash set once, and every answer is one lookup. Scanning `a` from the front makes the first yes the answer.

## Questions that lead there

1. Show `question`. Which letters of `a` also appear in `b`, and which index do we return?
2. How would you check one letter of `a` with no cleverness at all?
3. Show `compare-each`, then step through it. How many comparisons does it take to rule out one letter?
4. With 100,000 letters in each string and none shared, how many comparisons is that?
5. What do we ask about `b` again and again? Does the order of `b` matter to the answer?
6. So what could we remember about `b` after reading it once?
7. Show `ask-the-set`, then step through it. What happens when `b` repeats a letter?
8. When a lookup says no, how much of the grid does it settle?
9. When a lookup says yes, why can we stop without looking at the rest of `a`?
10. When are we allowed to return -1?

## Traps

- **Scanning b instead of a.** Ask: "Whose order decides which letter is first?" Let them run `order-trap`.
- **Returning the index in b.** Ask: "Which string does the index belong to?" Let them run `order-trap`.
- **Returning -1 at the first miss.** Ask: "What does one missing letter tell you about the letters after it?" Let them run `last-only`.
- **Returning 0 when nothing matches.** Ask: "How would the caller tell that from a match at the front?" Let them run `no-overlap`.

## Prerequisites

- Strings, and reading a letter by its index.
- What a set is, and what a lookup in it costs.
