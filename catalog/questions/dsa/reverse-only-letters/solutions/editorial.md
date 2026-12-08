## Collect the letters and put them back

Copy the letters of `s` into a list, in their original order. Then walk the string again. Each time you reach a letter position, take the last letter still in the list and write it there. Any other character is copied across unchanged.

Taking letters from the end of the list gives the reversed order. This is O(n) time and O(n) space, because of the extra list. It makes two passes, and it works, but the second list is not needed.

## Two pointers from both ends

Put the characters in an array. Keep a left index at the start and a right index at the end.

- If the left character is not a letter, move the left index forward.
- If the right character is not a letter, move the right index backward.
- If both are letters, swap them and move both indexes inward.

Stop when the indexes meet. Each index only moves forward or backward, so the work is O(n) time. Every swap is between two letters, so every symbol stays where it started.

Walk through `x9-ab`. The left index sits on `x` and the right index on `b`. Both are letters, so they swap: the string becomes `b9-ax`. Both indexes move inward. The left index skips `9` and `-`, and it meets the right index on `a`. The result is `b9-ax`.
