A hidden array `arr` has some numbers in it. Someone wrote down its running XOR: the value at position `i` of the list `pref` is `arr[0] ^ arr[1] ^ ... ^ arr[i]`, where `^` is bitwise XOR.

Given `pref`, return the hidden array `arr`. Only one array fits the list `pref`.

## Constraints

- `1 <= pref.length <= 10^5`
- `0 <= pref[i] <= 10^6`
