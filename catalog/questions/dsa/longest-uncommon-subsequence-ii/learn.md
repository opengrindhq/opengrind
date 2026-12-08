## Pattern

Compare each candidate with the others, and keep the best candidate that survives every comparison.

## Key insight

The longest uncommon string can always be an entry of the list itself. And an entry is ruled out by any other entry that contains it, including an identical copy.

## Questions that lead there

1. Which strings can possibly be the answer?
2. If a short string is uncommon, what does that say about the longer strings around it?
3. What does an identical copy in the list do to an entry?
4. How do you check whether one string fits inside another, with letters skipped?
5. Once every entry has been checked, which one do you keep?

## Traps

- **Looking only at how often a string appears.** Let them run `duplicate-hides`, where a unique word sits inside a repeated longer word.
- **Testing for a substring.** Let them run `gap-not-substring`, where the match needs letters skipped.
- **Forgetting an identical copy.** Ask them what happens when two entries are equal. Let them run `two-equal`.

## Prerequisites

- Strings and indexing.
- A single left-to-right pass that matches letters in order.
