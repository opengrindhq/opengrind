Design a class `ArrayWrapper` built from an array of integers.

- `ArrayWrapper(nums)` makes an instance that holds the integer array `nums`.
- `add(other)` returns the sum of every value in both arrays, this instance's and `other`, as an integer. An empty array adds zero.
- `to_string()` returns this instance's values as text: an opening square bracket, the values in their order separated by commas with no spaces, then a closing square bracket. An empty array prints as `[]`.

The picture shows the first example.

<figure data-figure="question"></figure>

`other` is a plain array, the one a second instance was built from. It may hold the same values as this instance's array, and then every value counts twice.

Some languages let a class change what `+` and text conversion do. Not all of them do, so here they are the methods `add` and `to_string`.

`add` returns an integer, not a new instance, so sums do not chain. Neither method changes any array: every answer comes from the array the instance was built with. A test may make a new instance part way through, and later calls go to the newest one.

## Constraints

- `0 <= nums.length <= 1000`
- `0 <= other.length <= 1000`
- `-10^6 <= nums[i], other[i] <= 10^6`
- At most `1000` calls in each test, the constructor included.
