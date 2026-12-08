## Compare each pair with the earlier ones

A string of length n has n - 1 neighbouring pairs. For each pair, look back at every earlier position and check whether the same two letters appeared there. If none did, count it. This is correct, but for each position it scans all the earlier ones, so the work is O(n^2) per string and O(1) extra space.

## Collect pairs in a set

A set keeps one copy of each value. For each string, add every neighbouring pair to a fresh set. The set's size is the number of different pairs, which is the answer. Each add costs constant time on average, so one string takes O(n) time and O(n) space. Create a new set for each string, so nothing carries over.

Walk through the first example, hello. The pairs are he, el, ll and lo. Each is new, so the set grows from 0 to 1, 2, 3 and then 4. The answer is 4.

The pair scan and the set give the same answers. The set just avoids looking back at earlier positions.

The total work over all strings is proportional to the total length of the input.
