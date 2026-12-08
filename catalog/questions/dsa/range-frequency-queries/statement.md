Design a class that holds an array of integers and answers how often a value appears in part of it.

Write the class `RangeFreqQuery`. Its constructor takes the array `arr`, indexed from 0. Its method `query(left, right, value)` returns how many times `value` appears in the part of the array from index `left` to index `right`, with both ends included.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i], value <= 10^4`
- `0 <= left <= right < arr.length`
- At most `10^5` calls will be made to `query`.
