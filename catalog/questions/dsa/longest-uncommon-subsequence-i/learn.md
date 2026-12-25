## Pattern

Reasoning from the definition: test the largest possible answer first, and find that it settles the question.

## Key insight

A string is a subsequence of itself. If the two strings differ, the other one can't make the longer one: it has too few letters, or, on a tie, none to spare. So the whole longer string, or either one on a tie, is uncommon.

## Questions that lead there

1. Show `question`. Name a string that `star` can make and `moon` can't.
2. How would you find the longest one with no cleverness at all? Show `every-string`, then step through it.
3. Which box held the longest green string? How many choices of letters would a word of 100 letters have?
4. What is the longest string any word can make by deleting letters?
5. Can `up` make `cup`? Show `too-long`, one stage at a time. Did it matter which letters `up` has?
6. Now take two different words of the same length. What happens if you delete even one letter? Show `same-length`.
7. When can no uncommon string exist? Show `twins`.
8. So what do you need to check, and what do you return?

## Traps

- **Comparing only the lengths.** Equal lengths don't mean equal strings. `same-length-distinct` returns -1 instead of 3.
- **Returning -1 when one string is inside the other.** Ask which of the two is really shared. `one-subsequence-of-other` returns -1 instead of 5.
- **Forgetting the equal case.** Returning the larger length every time gives 5 instead of -1 on `same-length-equal`.
- **Trying only the first string.** The second may be longer. `single-vs-longer` returns -1 instead of 6.

## Prerequisites

- What a subsequence is: letters kept in order, not necessarily side by side.
- Comparing two strings, and finding their lengths.
