## Pattern

Backtracking over subsets: build a group one word at a time, and cut a branch as soon as a word breaks the rule. A bitmask holds the letters taken.

## Key insight

A repeated letter never goes away when more words are added. So once two words share a letter, every group that holds both can be thrown out at once.

## Questions that lead there

1. Show `question`. Which words here can't stand in the same group, and why?
2. How would you find the best group with no cleverness at all? Show `every-group`, then step through it.
3. How many groups is that for 16 words?
4. At the last step, which two words had already spoiled the group? Could a third word repair it?
5. Which word of the fourth example can never be used, whatever else you pick? Show `letter-flags`, then step through it.
6. What must you remember about the words already taken to know whether the next one fits?
7. How can one number hold that, and how do you compare it with a new word?
8. When a word clashes, which boxes of the tree can you cross out? Show `cut-search`, then step through it.
9. Why does leaving out the first word help here?
10. When does this search cut nothing at all?

## Traps

- **Taking each word that fits, in list order.** Ask: "Could you do better by leaving out the first word?" Let them run `greedy-trap`.
- **Forgetting that a word can repeat a letter inside itself.** Ask: "Can a word such as aa ever be part of a good text?" Let them run `repeat-trap`.
- **Expecting at least one word to fit.** Ask what to return when every word repeats a letter. Let them run `lone-repeat`.

## Prerequisites

- Recursion, trying one choice at a time and backing out.
- Sets of letters, and the bits of a number: `|` to add a flag, `&` to compare.
