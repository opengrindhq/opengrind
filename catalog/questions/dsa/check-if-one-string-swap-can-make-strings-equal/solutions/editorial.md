## Try every swap

If the strings are already equal, the answer is yes. Otherwise, try every pair of positions in `s1`, swap their letters, and check whether the result equals `s2`. If any swap works, the answer is yes. This is correct. With up to 100 letters there are about 5,000 pairs, and each check takes up to 100 steps: O(n³) time, O(n) space.

## Compare the mismatched positions

One swap changes at most two positions. So look only at the places where the strings differ.

- No differences: the strings are equal, so the answer is yes.
- One difference: a swap would have to change a second position too, so the answer is no.
- Two differences at `i` and `j`: one swap works only if the letters cross over, meaning `s1[i]` equals `s2[j]` and `s1[j]` equals `s2[i]`.
- Three or more: no single swap can fix them, so stop there and answer no.

Walk through `s1 = "cat"` and `s2 = "act"`. Positions 0 and 1 differ, and 2 matches. Check the crossing: `s1[0]` is `c` and `s2[1]` is `c`, and `s1[1]` is `a` and `s2[0]` is `a`. Both hold, so the answer is yes. Swapping the first two letters of `s2` gives `cat`.

Now `"listen"` and `"silent"`. Positions 0, 2 and 3 already differ, so the third difference is found at position 3 and the scan stops there. The answer is no.

The scan reads each position once: O(n) time, O(1) space.
