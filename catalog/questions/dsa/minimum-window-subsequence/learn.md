## Pattern

Dynamic programming over two strings: one stored start for each prefix of the second, updated in one pass over the first.

## Key insight

Of all the matches that end at one place, the latest start gives the shortest piece. So each prefix of `s2` needs only its latest start.

## Questions that lead there

1. Show `question`. Must the letters of `s2` sit next to each other in the piece? Must they stay in order?
2. Which letter must the shortest piece begin with, and why?
3. From one start, how do you find where the piece ends? Why take the first copy of each letter? Show `every-start`, then step through the row for start 1.
4. The first start gave a full match. Can we stop there? Step through the row for start 5.
5. For 20,000 letters, how many could each start read?
6. Now fix the end instead. If two matches end at the same letter, which start do you want?
7. So what is worth remembering for `a`, for `ab` and for `abc`? Show `latest-starts`, then step through it.
8. When a `b` is read, where does the start for `ab` come from?
9. At the second `b`, why is it safe to forget the old start?
10. If `s2` is `aa`, one letter ends both prefixes. Which one must you update first?

## Traps

- **Counting letters only.** Ask: "Does the order of the letters in the second string matter?" Let them run `reversed-order`.
- **Returning the first full match.** Ask: "Could a later start give a shorter piece?" Let them run `first-match-long`.
- **Updating the shortest prefix first.** One letter is then used twice. Let them run `repeated-letters`.
- **Ties.** When two pieces have the same length, the one that starts further left wins. Let them run `tie-two-texts`.

## Prerequisites

- Subsequences: letters kept in order, with gaps allowed.
- Filling a small table from values already in it.
