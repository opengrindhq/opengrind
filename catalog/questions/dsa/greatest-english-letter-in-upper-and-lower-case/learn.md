## Pattern

Put the items in a set, then check the possible answers from the best one down.

## Key insight

There are only 26 possible answers. Check them from Z down, and the first letter with both forms in the set is the greatest.

## Questions that lead there

1. Show `question`. Z is the greatest letter in this string. Why isn't it the answer?
2. How would you test whether one letter of the string counts?
3. Do that for every letter. Show `search-each`, then step through it. What does the grid tell you about the work?
4. Every search asks whether some letter is in the string. What could you store in one pass so that each answer comes at once?
5. How many different answers are possible, apart from the empty string?
6. If you want the greatest, in what order would you check those letters? Show `scan-down`, then step through it.
7. R has both forms too. Why is it safe to stop before reaching it?
8. What do you return if you get past A?

## Traps

- **Returning the first letter with both forms.** Order in the string says nothing about order in the alphabet. Let them run `first-match-trap`.
- **Taking the greatest letter without checking both forms.** Ask: "Is its other form there?" Let them run `example-2`.
- **Checking from A up and stopping at the first match.** That finds the smallest letter with both forms. Let them run `example-1`.
- **Returning the lowercase form.** Let them run `both-forms-pair`.

## Prerequisites

- Looping over a string.
- A set, and asking whether it holds an item.
- Changing a letter between lowercase and uppercase.
