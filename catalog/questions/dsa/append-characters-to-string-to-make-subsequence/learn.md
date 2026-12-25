## Pattern

Two pointers moving the same way: one position in each string, and the one in `t` moves only on a match.

## Key insight

Added letters go after all of `s`, so `s` must hold a prefix of `t`. Match each letter of `t` at its first chance. A later copy leaves less of `s` for the rest of `t`, never more. What is not matched at the end must be added.

## Questions that lead there

1. Show `question`. Where do the added letters go? Which part of `t` must `s` already hold?
2. How could you find the longest prefix that fits, without any trick? Show `prefixes`, then step through it.
3. What is read again and again there? What would it cost with two long strings?
4. Two prefixes, one a letter longer than the other. Which of their matches are the same?
5. So what is the least you must remember while you read `s` once? Show `walk`, then step through it.
6. The letter you need appears twice in `s`. Which one should you match? What would the later one leave you?
7. The letter of `s` is not the one you need. What happens to your position in `t`?
8. When `s` ends, how do you know the answer? What if all of `t` is matched?
9. What goes wrong if you start from the last letters? Show `from-back`, then step through it.

## Traps

- **Checking only that a letter appears.** Ask: "Could every letter of t be in s and still not fit?" Let them run `order-trap`.
- **Moving along t on every letter of s.** Ask what must be true before the count goes up. Let them run `one-letter-s`.
- **Matching from the back.** Ask: "Which end of t must s already hold?" Let them run `suffix-trap`.
- **Reading past the end of t.** Ask which letter is needed once all of t is matched. Let them run `small-random-b` in Python or Java, which stop with an error there.

## Prerequisites

- Strings, and reading a letter by its position.
- What a subsequence is.
- A single pass over a string.
