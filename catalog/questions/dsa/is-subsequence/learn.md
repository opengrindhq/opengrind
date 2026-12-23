## Pattern

Two pointers moving the same way: one position in each string, and the one in `s` moves only on a match.

## Key insight

Take each letter of `s` at its first chance in `t`. A later copy leaves fewer letters for the rest of `s`, never more, so the first match is always safe.

## Questions that lead there

1. Show `question`. Which letters of `t` would you delete to get `s`?
2. How could you be sure without any trick, by answering it for shorter beginnings first? Show `table`, then step through it.
3. What does the last cell have to be for the answer to be `true`?
4. Now take only the first letter of `s`. Where do you look for it, and where do you look for the next one? Show `cut`, then step through it.
5. If a letter appears twice in `t`, which one should you take? What does a later one leave you?
6. What do the cuts cost when `t` is long? Do you ever look at the part cut off?
7. So what is the least you must remember while reading `t`? Show `walk`, then step through it.
8. How many letters of `s` is each letter of `t` compared with? Which cells are crossed out, and why?
9. When `t` ends, how do you know the answer? Show `walk-fails`, then step through it.

## Traps

- **Counting letters.** Ask: "Does the order of the letters in t matter?" Let them run `reversed-order`.
- **Matching place by place.** Ask what happens when there are letters in between. Let them run `gapped-match`.
- **Moving in s on every letter of t.** Ask what i stands for when the letters differ. Let them run `reversed-order`.
- **Saying yes when t ends first.** Ask what i must be at the end. Let them run `repeats-short`.
- **Reading past the end of s.** Ask which letter is needed once all of s is found. Let them run `empty-s-long-t` in Python or Java, which stop with an error there.

## Prerequisites

- Strings and reading a letter by its position.
- A single pass over a string.
