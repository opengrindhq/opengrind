## Pattern

Compare each word with the last word kept, and treat neighbouring words that match as one run. Keep the first word of each run.

## Key insight

A removed word has the same letters as the word kept before it, so removing it never changes a later comparison. One pass is enough. Sorting a word's letters gives it a key that all its anagrams share, so a word starts a new run exactly when its key differs from the last key.

## Questions that lead there

1. Show `question`. Why does eat go, and why does nap stay?
2. How would you do it with no cleverness at all, sweeping the list again after each removal?
3. Once eat is removed, which word is directly before ate? Could the answer for ate have changed?
4. So how many passes over the list do you need?
5. Two words are anagrams. What is the same about them, and what is different?
6. What could you do to tea and to eat so that both come out as the same string?
7. Show `runs`, then step through it. Which words give a new last key?
8. Why is the first word of a run never removed?
9. What if an anagram of the word is further back? Show `far-back`, then step through it.
10. What if you always compare with the first word? Show `first-only`, then step through it. Which step goes wrong?

## Traps

- **Removing a word because of an anagram further back.** Ask which word is directly before ba in ab, cd, ba. Let them run `far-apart`.
- **Always comparing with the first word.** Ask which word dc should be compared with. Let them run `second-group`.
- **Comparing which letters appear, not how many of each.** Ask whether aaaa and aaa are anagrams. Let them run `repeated-letters`.
- **Removing from the list while stepping through it by position.** Ask which word moves into the gap, and whether the loop ever reads it. Let them run `example-1`.

## Prerequisites

- Sorting the letters of a string.
- Walking a list while remembering one earlier value.
