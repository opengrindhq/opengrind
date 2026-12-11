Design a class `ArrayWrapper` built from an array of integers.

- `ArrayWrapper(nums)` makes an instance that holds the integer array `nums`. `nums` may be empty.
- `add(other)` adds this instance to another one and returns the sum of every element of both arrays, as an integer. An empty array adds zero.
- `to_string()` returns this instance's elements as text: an opening square bracket, the values in their order separated by commas with no spaces, then a closing square bracket. An empty array prints as `[]`.

In some languages you would write the sum as `a + b` and the text as a string conversion. Not every language lets a class change what `+` does, so here they are the methods `add` and `to_string`.

The tests pass the other instance by its array: `other` is the array the second instance was built from. Your code may build a second `ArrayWrapper` from it or read it directly. `other` may be the same values as this instance's array, which counts every element twice.

The sum is a plain integer, not a new instance, so sums do not chain. Neither method changes any array: an instance can be added many times and printed before or after, and it always holds the array it was built with. A test may make a new instance part way through; later calls go to the newest one.

## Constraints

- `0 <= nums.length <= 1000`
- `0 <= other.length <= 1000`
- `-10^6 <= nums[i], other[i] <= 10^6`
- At most `1000` calls in each test, the constructor included.
