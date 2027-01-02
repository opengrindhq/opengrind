## Pattern

Longest common prefix: compare the strings one position at a time, from the left, until a position differs or a string ends.

## Key insight

Deleting from the end leaves each string with its own start. So the final string is a start that all three share, and the longest one costs the fewest moves.

## Questions that lead there

1. Show `question`. Which letters of a string can a move take away, and which are always the last to go?
2. Suppose the three strings end up equal. What do you know about the letters left in each one?
3. If each string keeps a certain number of letters, how many moves did that take in total?
4. So is it better to keep more letters or fewer? Which length would you try first?
5. That length fails. What would you try next? Show `lengths`, then step through it.
6. Which letters does this read again and again?
7. Now read one position across all three strings. What must be true for its letter to stay? Show `columns`, then step through it.
8. One position differs. Could a match further right still help? Why not?
9. What if the shortest string runs out before any position differs? Show `short-string`, then step through it.
10. What if the first letters already differ? Show `no-start`.

## Traps

- **Comparing only two strings.** Ask: "Does the third string have a say?" Let them run `third-string-differs`.
- **Cutting to the shortest length without comparing.** Ask: "Same length, but are they the same letters?" Let them run `long-shared-stop`.
- **Counting matches after a mismatch.** Ask: "Can a later letter stay if an earlier one differs?" Let them run `first-letters-differ`.
- **Forgetting the case with no answer.** Ask: "How many letters would each string keep here? Is that allowed?" Let them run `example-2`.
- **Reading past the end.** Ask: "Which letter does a string have after it has ended?" Let them run `one-prefix-of-two`.

## Prerequisites

- Strings, and reading one letter by its position.
- A loop that can stop early.
