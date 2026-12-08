## Compare every pair of strings

Take each string of the first list and compare it with each string of the second. When two strings match, their index sum is the first position plus the second. Keep the matches with the least sum, adding a string when it ties the current least sum.

With lists of 1,000 strings each, this makes a million comparisons, so the time is O(n * m). At these limits that is fast enough, but the work grows with the product of the two lengths. The extra space is only the answer.

## Store positions of one list, walk the other once

Put each string of the first list into a lookup table, with its position as the value. Then walk the second list once. For each string, look it up. If it is there, its index sum is its stored position plus its position in the second list.

Keep the least sum seen so far and the strings that reach it. A smaller sum resets the answer to that one string. An equal sum adds the string to the answer.

On the first example, the lookup holds `cat` at 0, `dog` at 1, and `fish` at 2. Walking `bird`, `dog`, `cat`: `bird` is not found. `dog` is at 1 in the second list, so its sum is 1 + 1 = 2. `cat` is at 2 in the second list, so its sum is 0 + 2 = 2. Both tie, and the answer is `dog` and `cat`.

Building the lookup costs O(n), and the walk costs O(m), so the time is O(n + m). The lookup uses O(n) space.
