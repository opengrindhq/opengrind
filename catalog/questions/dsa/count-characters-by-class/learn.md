## Pattern

Read a text once, sort each character into one of a few groups, and keep a count for each. One special character ends the reading early.

## Key insight

The three groups share no character, so each character raises at most one count, and one reading fills all three. The dollar sign is checked before the groups, so nothing after it is ever read.

## Questions that lead there

1. Show `question`. Where does the reading end? Which characters are never read?
2. You could read the text once for letters, once for digits and once for whitespace. What gets repeated?
3. Can one character belong to two groups? So how many counts can one character change?
4. What do you need to remember about the characters already read? Show `walk`, then step through it.
5. What happens at the dollar sign, and why is it checked first? Show `read-on` for a loop with no such check.
6. A capital A comes up. Which count changes? Does the reading end? Show `no-group`, then step through it. Show `own-checks` if they use the language's own letter check.
7. What does the loop do if there is no dollar sign? What does an empty text give?

## Traps

- **Reading past the dollar sign.** Ask: "What happens to the characters after the first dollar sign?" Let them run `stop-at-dollar`.
- **Counting capital letters.** Ask: "Is a capital H between a and z?" Let them run `capitals-and-symbols`.
- **Counting accented letters.** Ask: "Does the language's own letter check say yes to é?" Let them run `accented-letters`.
- **Counting every kind of whitespace.** Ask: "Which three whitespace characters does the task name?" Let them run `carriage-return`.

## Prerequisites

- Looping over the characters of a string, and leaving a loop early.
- Checking whether a character lies in a range, such as `a` to `z`.
