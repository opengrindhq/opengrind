## Try strings in dictionary order

Walk every string of length `n` in dictionary order, and return the first one whose letter values add up to `k`. This is correct, since the first match in order is the answer. But there are 26^n strings, so it only works for very short strings.

## Fill from the back

Every letter is worth at least 1, so start with `n` letters of value 1, all `a`. That uses `n` points. The `k - n` points left are spare, and each letter can take at most 25 of them, to reach `z`.

Dictionary order is decided by the first letter that differs. So the earlier letters should stay as small as possible. Put the spare value at the end: walk from the last position back to the first, and give each position as much spare as it can take, up to 25. Stop when the spare runs out.

Take `n = 3` and `k = 30`. The spare is 30 - 3 = 27. The last letter takes 25 and becomes `z`, leaving 2. The middle letter takes 2 and becomes `c`, leaving 0. The first letter stays `a`. The answer is `acz`, and its total is 1 + 3 + 26 = 30.

Each position is visited once, so the time is O(n), and the output takes O(n) space.

A front-to-back walk that checks the reachable range for the rest of the string also gives the answer, in O(26 × n) time. The walk from the back is simpler to prove, and it is the one to write.
