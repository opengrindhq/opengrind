## Sort both strings and find the first difference

Sort the letters of `s` and of `t`. Walk the two sorted lists together. Where they first differ, the letter of `t` is the extra one. Sorted order means the extra letter lines up with a mismatch, and if the lists agree on every position of `s`, the extra letter must be the last letter of `t`.

This is correct. Sorting costs O(n log n) time and the sorted copies cost O(n) space. At 1,000 letters that is quick, so it is fast enough, but there is a shorter route.

## Cancel every pair with XOR

Take the code of every letter in both strings and combine them with the bitwise XOR, starting from zero. XOR-ing a value with itself gives zero, so every letter that appears in both strings cancels out in pairs. The order does not matter, and a repeated letter still pairs off, because each copy is XOR-ed in once. What is left is the code of the extra letter.

Take `xyz` and `zyxw` as a walkthrough. The codes are x = 120, y = 121, z = 122 and w = 119. XOR-ing the letters of `s` gives 123. XOR-ing in z, y and x from `t` brings it back to 0, since each of those letters now appears twice. XOR-ing in w leaves 119, which is the letter w.

This reads each letter once and keeps one number, so it is O(n) time and O(1) space.
