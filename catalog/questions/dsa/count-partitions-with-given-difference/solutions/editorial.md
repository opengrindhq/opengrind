Let the first group sum to `S1` and the second to `S2`. Together they make the total, so `S1 + S2` equals the total, and `S1 - S2` equals the difference. Adding the two equations gives `S1` = (total + difference) / 2. So the question becomes: how many subsets of the array sum to that one fixed number?

**Check every split.** Try every choice of the first group, work out both sums, and count the choices whose difference is right. This is correct, but with 200 values there are 2^200 choices, so it can't finish.

**Count subsets of the target sum.** First check the parity of total plus difference, and check that the difference is not more than the total. If either fails, the answer is 0. Otherwise let `target` be (total + difference) / 2. Keep a list `ways`, where `ways[s]` counts the subsets that sum to `s`, starting with `ways[0] = 1`. For each value, walk the sums from `target` down to the value and add `ways[s - value]` to `ways[s]`. Take the modulo as you go. The time is O(n * total), and the space is O(total).

**Walkthrough.** Take arr `[1, 1, 2, 3]` and difference 1. The total is 7, so the target is 4. Counting subsets of `[1, 1, 2, 3]` that sum to 4 gives 3: `{1, 3}`, the other 1 with 3, and `{1, 1, 2}`. Each of these leaves a group summing to 3.
