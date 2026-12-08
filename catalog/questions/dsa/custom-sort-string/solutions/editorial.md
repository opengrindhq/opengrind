## Sort the letters by their rank in order

Give each letter of `order` its position as a rank. Every other letter gets a rank after the last one, so it sorts to the end. Sort the letters of `s` by rank. Equal letters stay together, and the letters in order come out in the order given. O(n log n) time, O(n) space. At 200 letters this is quick.

## Count the letters, then write them in order

Count how often each letter appears in `s`. Walk through `order` from its first letter, and write that letter as many times as it was counted. Then append the letters of `s` that are not in `order`, in the order they appear in `s`. Those may go anywhere, so keeping their original sequence is fine.

No sorting is needed, because each letter of `order` is written in one block. O(n + 26) time, O(n) space.

On the first example, `order = "zyx"` and `s = "xabzyzq"`: the counts are x 1, a 1, b 1, z 2, y 1, q 1. Walking `order`, write z twice, then y once, then x once: `zzyx`. The letters not in order are a, b and q, in that order: `ab` then `q`. The answer is `zzyxabq`.

Any valid answer is accepted, so the checker confirms the rule rather than comparing with one string.
