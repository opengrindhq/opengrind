## Pattern

Two pointers from both ends that stop at the first mismatch, then one short retry on each side of it.

## Key insight

Until the first mismatch, the letters tell you nothing about removals. At that mismatch, one of the two letters must go, and there are only two choices to check. Once a removal is made, the rest must be a plain palindrome.

## Questions that lead there

1. Where do the two ends first disagree? What does one removal have to fix?
2. Which letter could be the stray one? How many choices are there?
3. After you remove one letter, what kind of check is left?
4. Does the check after the removal ever need to remove a second letter?
5. How many times does each letter get looked at?

## Traps

- **Always removing the left letter.** Ask: "What if the stray letter sits on the right?" Let them run `right-deletion-needed`.
- **Counting mismatches.** Ask: "Does one mismatched pair always mean one removal is enough?" Let them run `mismatch-count-trap`.
- **Forgetting the palindrome already.** Ask what should come back for a string that needs no removal. Let them run `already-palindrome`.

## Prerequisites

- Comparing letters from both ends of a string.
- Writing a plain palindrome check.
