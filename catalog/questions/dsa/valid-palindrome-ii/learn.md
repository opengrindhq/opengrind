## Pattern

Two pointers from opposite ends. They stop at the first pair that differs, and one removal is tried on each side of it.

## Key insight

Only the first pair that differs matters. Remove any letter but those two, and either the pair still differs or the result is one we check anyway. So two plain palindrome checks settle it.

## Questions that lead there

1. Show `question`. Is this word a palindrome? Which letter would you remove?
2. How would you find that letter with no cleverness at all? Show `every-removal`, then step through it.
3. How many letters does that read for a string of 100,000?
4. Compare the word from both ends. Which is the first pair that differs? Show `two-suspects` up to the word.
5. Remove a letter between those two. Which letters face each other now? Show the rows between the pair.
6. Remove an outer letter instead. What does its old partner face now? What if those two were equal? Show the rows outside the pair.
7. So how many rows are left to check? Show `one-skip`, then step through it.
8. Inside one of those checks, another pair differs. Can you remove a second letter? Show `both-fail`, then step through it.
9. What if no pair ever differs? Show `no-mismatch`.

## Traps

- **Always removing the left letter.** Ask: "What if the extra letter is on the right?" Let them run `right-deletion-needed`.
- **Counting the pairs that differ.** Ask: "In the word xyz, only one pair differs. Which removal fixes it?" Let them run `mismatch-count-trap`.
- **Allowing a second removal inside the check.** Ask: "How many removals are left once you are in the check?" Let them run `no-answer-short`.
- **Forgetting that no removal is allowed too.** Ask what to return for a word that is already a palindrome. Let them run `already-palindrome`.

## Prerequisites

- Reading a letter of a string by its position.
- Checking a palindrome by comparing letters from both ends.
