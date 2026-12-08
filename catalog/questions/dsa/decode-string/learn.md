## Pattern

Groups that open and close, where the text outside a group has to be kept until the group closes.

## Key insight

A closing bracket always closes the most recent bracket still open. So each opening bracket can save the text and count outside it, and the matching closing bracket can restore them, in last-in, first-out order.

## Questions that lead there

1. Take `2[ab]`. When the closing bracket arrives, what text do you have, and what do you still need?
2. Take `a2[bc]d`. Where does the a go when the bracket opens, and when do you need it again?
3. In `2[x3[y]z]`, which bracket closes first? Which one was opened most recently?
4. When a closing bracket appears, which saved state should you go back to?
5. What changes when the count has two digits, such as 12?

## Traps

- **Reading one digit as the count.** Ask: "What does 12 mean if you read one digit at a time?" Let them run `two-digit-count`.
- **Forgetting the text before the bracket.** Ask: "Where did the a go in a2[bc]d?" Let them run `prefix-kept`.
- **Losing the letters outside an inner group.** Ask what should happen to the letters around the inner bracket once it closes. Let them run `deep-nest`.

## Prerequisites

- Reading a string one character at a time, and telling digits from letters.
- Last-in, first-out order: saving something and getting the latest saved thing back.
