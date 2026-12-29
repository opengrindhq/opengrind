## Pattern

Two pointers: match a palindrome from its two ends inward, and look up the best middle worked out in advance by growing from each centre.

## Key insight

In a palindrome made from both strings, the first letter comes from `s` and the last from `t`. Match them inward for as long as they are equal. What is left is a palindrome inside one string, and its length is already known.

## Questions that lead there

1. Show `question`. Which pieces would you join here, and may one of them be empty?
2. How would you find the answer with no cleverness? Show `every-join`, then step through it.
3. About how many joins is that for two strings of 30 letters? Is that fast enough?
4. Most joins fail. Which two letters of the joined word tell you so first?
5. If those two match, which two do you compare next? When does that have to stop?
6. When it stops, which string can the middle come from?
7. Can you know the longest palindrome starting or ending at each letter before you begin? Show `middles`, then step through it.
8. Now put them together. Show `ends-in`, then step through it. What sum gives each cell?
9. If the first two letters differ, what does the same rule give you?
10. If the next letters match, could stopping early ever give a longer word?

## Traps

- **Needing a letter from both strings.** Ask: "Can one piece be empty?" Let them run `only-t-palindrome`.
- **Searching the one long word.** Ask: "Must the piece of s reach the end of s?" Let them run `middle-in-t`.
- **Taking the middle from s only.** Ask what is left once s has run out. Let them run `example-3`.
- **Counting the pairs and adding no middle.** Ask which letter needs no partner. Let them run `example-1`.

## Prerequisites

- What a substring is, and how to list them all with a start and an end.
- Checking whether a word reads the same both ways.
- Growing a palindrome outward from its centre.
