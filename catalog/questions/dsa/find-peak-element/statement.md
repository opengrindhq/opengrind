You get a list of integers `nums`, indexed from 0. A **peak** is an element strictly larger than the element before it and the element after it. The places just outside the list, before the first element and after the last, count as smaller than any number.

Return the index of any peak. If there are several, any one of their indices is accepted.

<figure data-figure="question"></figure>

In this list both 5 and 8 are peaks. 5 has nothing before it, so it only has to beat the 3 after it.

Neighbours are never equal, so there is always at least one peak. The same value may appear in places that aren't side by side.

Your solution must run in O(log n) time.

## Constraints

- `1 <= nums.length <= 1000`
- `-2^31 <= nums[i] <= 2^31 - 1`
- `nums[i] != nums[i + 1]` for every `i` where both exist.
