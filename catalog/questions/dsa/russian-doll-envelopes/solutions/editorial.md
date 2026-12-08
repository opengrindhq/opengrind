## Best nest ending at each envelope

Sort the envelopes by width, and by height descending when widths tie. Then, for each envelope, look at every earlier envelope that fits inside it. Its best nest is one more than the largest best-nest value among those earlier envelopes (or 1 if none fits). Keep the largest value over all envelopes.

This is correct, because any nest ends at some envelope, and the envelopes before it are all checked. It costs O(n²) time, since each pair is compared once, and O(n) extra space for the best nest sizes.

## Sort, then longest rising run of heights

After sorting, a nest is a run of heights that strictly rises. Equal widths must not chain, which is why heights go in descending order inside a width: a tied envelope then has a height no larger than its twin's, so it cannot join its twin's run.

Keep a list `tails`, where `tails[k]` is the smallest last height of any run of length `k + 1`. For each height, binary search for the first entry that is not smaller than it. If there is none, the run grows by one. Otherwise that entry is replaced, which keeps the list sorted and never makes a run worse. The list length is the answer.

On the first example, `[[3, 5], [4, 6], [6, 7], [2, 2], [4, 4]]`, the sorted order is `(2, 2)`, `(3, 5)`, `(4, 6)`, `(4, 4)`, `(6, 7)`:

| Envelope | Height | Tails before | Action | Tails after |
|---|---|---|---|---|
| (2, 2) | 2 | [] | append | [2] |
| (3, 5) | 5 | [2] | append | [2, 5] |
| (4, 6) | 6 | [2, 5] | append | [2, 5, 6] |
| (4, 4) | 4 | [2, 5, 6] | replace 5 | [2, 4, 6] |
| (6, 7) | 7 | [2, 4, 6] | append | [2, 4, 6, 7] |

The list has four entries, so four envelopes nest: `(2, 2)`, `(3, 5)`, `(4, 6)` and `(6, 7)`.

The sort costs O(n log n) time. Each height costs one binary search, O(log n), so the search adds O(n log n). The extra space is O(n).
