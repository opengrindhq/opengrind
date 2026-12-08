## Pattern

Choose or skip, one item at a time, with the search cut short as soon as a choice breaks the rule.

## Key insight

Two words can be used together only if they share no letter. So taking a word rules out every word that shares a letter with it. Keep the letters used so far as a set of 26 flags, and skip any word that clashes with them. The search then visits only the groups that can still be valid.

## Questions that lead there

1. Which words can never be part of an answer, whatever else you pick?
2. How many groups of up to 16 words are there?
3. If two words share a letter, what happens to every group that contains both?
4. What do you need to remember about the words already taken to know whether the next one fits?
5. How can a single number hold that memory?

## Traps

- **Taking words greedily in list order.** Ask: "Would a shorter word taken first leave room for two longer ones?" Let them run `greedy-trap`.
- **Forgetting that a word can repeat a letter inside itself.** Ask: "Can a word such as aa ever be part of a good text?" Let them run `repeat-trap`.

## Prerequisites

- Recursion and searching the choices one at a time.
- Sets of letters, and a single number used as a set of flags.
