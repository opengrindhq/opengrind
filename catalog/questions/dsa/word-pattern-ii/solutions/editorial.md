The pattern is short and so is the string, so a search over the choices is small enough. The work is to make sure every choice respects both directions of the mapping.

## Backtrack over the pieces

Go through the pattern one letter at a time, keeping the current position in `s`. If the letter already has a piece, check that `s` continues with that piece here, and move on. If it does not, try every piece that starts at the current position and is not already taken by another letter. Give the letter that piece, record it as taken, and recurse on the rest of the pattern. If the recursion fails, take the piece back and try the next one. When the whole pattern is placed, the answer is yes only if the position has reached the end of `s`.

The worst case tries many splits, roughly exponential in the lengths, but both lengths are at most 20 and most branches fail within a few steps. Space is the recursion depth plus the map and set, O(n + m) for string length n and pattern length m.

Walk-through with `abba` and `dogcatcatdog`. Letter a tries the shorter pieces `d` and `do` first, and each fails later on, so it takes `dog`. Letter b starts at position 3. It tries `c` and `ca`, which fail because the pattern cannot line up after them, then takes `cat`. The next letter is b again, and `cat` matches the next three characters. The last letter is a, and `dog` matches, since a already stands for it. The string is used up, so the answer is true.

Two bugs to avoid: letting two letters share a piece, and forgetting to undo a choice that led to a dead end.
