## Walk the pairs

The list is a run of pairs. The first number of each pair is how many copies to write, and the second is the value. Walk the pairs from left to right and, for each one, append its value as many times as its count. The pairs are already in the order the answer needs, so nothing has to be sorted or rearranged.

On the first example, `nums = [2, 5, 1, 3]`:

| Pair | Count | Value | Answer after this pair |
|---|---|---|---|
| (2, 5) | 2 | 5 | [5, 5] |
| (1, 3) | 1 | 3 | [5, 5, 3] |

The walk reads each pair once. It takes time proportional to the length of the answer, `m`, because every element of the answer is written once. The answer itself is the only extra storage, so the space is also O(m). Here the answer can hold at most 5,000 numbers, so this runs well within the limits.

Two shortcuts are wrong. Adding up copies per value merges pairs that should stay apart. Sorting the answer moves values out of their place. Walking the pairs in order avoids both.
