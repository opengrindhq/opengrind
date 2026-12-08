## Scan the words once

Walk through `s` one character at a time. Skip whitespace. When you reach a letter, remember where that word starts, then move on until the next whitespace. Now the word is a run of letters from `start` to `end`.

Check that run with two indices, one at each end. Compare the lowercase letters at the two indices. If they differ, the word isn't a palindrome, so stop. If they match, move both indices one step toward the middle. If the indices meet or cross, every pair matched and the word is a palindrome, so add one to the count.

Walk through `level noon kayak run`:

| Word | Pairs compared | Result | Count |
|---|---|---|---|
| level | l-l, e-e | palindrome | 1 |
| noon | n-n, o-o | palindrome | 2 |
| kayak | k-k, a-a, the y in the middle is alone | palindrome | 3 |
| run | r-n | not a palindrome | 3 |

The answer is 3.

Each character is looked at a bounded number of times: once when the scan finds the end of its word, and at most once more during the pair check. So the whole pass is O(n) time. Only a few indices and a counter are kept, so the extra space is O(1).

The same idea works without building a reversed copy of any word. Building one would cost extra memory for every word, and the pair check finds a mismatch just as fast.
