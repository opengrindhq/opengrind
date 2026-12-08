## Compare every window

For each pattern, try every starting position in the word where the pattern could fit. Take the slice of the word that starts there and has the pattern's length. If the slice equals the pattern, count that entry and move on to the next one.

A word has at most 100 starting positions, and each comparison looks at no more than 100 characters. With at most 100 patterns, the total work is bounded by about a million character comparisons: O(P · W · L) time for P patterns, a word of length W and longest pattern L, and O(1) extra space apart from the slices. At these limits this is fast enough, so it is a fair first answer.

Walk through example 1: patterns xy, yz, x, zz; word xyzxq. The pattern xy matches the slice at position 0. The pattern yz matches at position 1. The pattern x matches at position 0. The pattern zz matches nowhere. The count is 3.

## Containment check

A pattern counts exactly when it appears somewhere in the word. Most languages have a built-in question for that. Ask it once per entry and add one for each yes. The time is the same bound as above, O(P · W · L), and the space is O(1).

This is the answer to write in the interview. Say what it does before writing it, then check the zero-match case and the duplicated-entry case.
