## Pattern

A stack of saved states, for groups that open and close. What stands outside a group waits until the group closes.

## Key insight

A closing bracket always closes the group that opened last. So each opening bracket saves the text and count before it, and the matching closing bracket takes back the pair saved last.

## Questions that lead there

1. Show `question`. Which group could you write out first, and why not the outer one?
2. What does the string look like after that, and what can you do next? Show `innermost-first`, then step through it.
3. How often is the same letter read again when groups are nested deeply?
4. Now read `x2[ab]y` once, from the left. At the opening bracket, what do you have, and why can't you use the 2 yet?
5. At the closing bracket, what do you need back? Show `one-group`, then step through it.
6. In `3[ab2[c]]`, two groups are open at the c. Which one closes first, and which saved pair does it need?
7. What kind of container hands you the latest saved thing first? Show `nested`, then step through it.
8. What changes when the count has two digits, such as 10? Show `one-digit`, a run that gets it wrong, and step through it.

## Traps

- **Reading one digit as the count.** Ask: "What does 12 mean if each digit replaces the one before?" Let them run `two-digit-count`.
- **Forgetting the text before the bracket.** Ask: "Where did the a go in a2[bc]d?" Let them run `prefix-kept`.
- **Losing the letters around an inner group.** Ask what the outer group's text is just after the inner one closes. Let them run `deep-nest`.
- **Not setting the count back after an opening bracket.** Ask what the inner count becomes in `3[ab2[c]]` if the 3 is still there. Let them run `example-2`.

## Prerequisites

- Reading a string one character at a time, and telling digits from letters.
- A stack: the thing saved last is the first one taken back.
