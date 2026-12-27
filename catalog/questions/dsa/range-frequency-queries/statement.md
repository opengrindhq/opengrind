Design a class that holds an array of integers and answers how often a value appears in part of it.

Write the class `RangeFreqQuery`:

- `RangeFreqQuery(arr)` takes the array `arr`, indexed from 0. The array never changes.
- `query(left, right, value)` returns how many times `value` appears from index `left` to index `right`, with both ends included. If it doesn't appear there, return 0.

<figure data-figure="question"></figure>

The values in `arr` are in no special order and can repeat. A query may ask for a value that isn't in the array.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i], value <= 10^4`
- `0 <= left <= right < arr.length`
- At most `10^5` calls will be made to `query`.
