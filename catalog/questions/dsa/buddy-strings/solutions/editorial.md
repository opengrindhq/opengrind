## Check the mismatched positions

A swap changes at most two positions. So start by listing the positions where `s` and `goal` differ.

If the strings have different lengths, no swap can make them equal, so the answer is `false`.

If nothing differs, the swap has to leave the string as it is. That only happens when the two letters swapped are the same. So the answer is `true` exactly when some letter appears at least twice in `s`. Scan the letters once and stop at the first repeat.

If exactly two positions differ, the swap has to be those two positions. The letter at the first must equal the letter at the second in `goal`, and the reverse. If both hold, the answer is `true`; otherwise it is `false`.

If three or more positions differ, one swap can't fix them, so the answer is `false`. The list can stop growing as soon as it holds three positions.

On the first example, `s = "cab"` and `goal = "cba"`. The strings differ at positions 1 and 2. At position 1, `s` has `a` and `goal` has `b`; at position 2, `s` has `b` and `goal` has `a`. The letters cross over, so the answer is `true`.

The loop over positions is O(n) time. The repeat check stores at most the 26 lowercase letters before it finds a repeat, so the extra space is O(1).
