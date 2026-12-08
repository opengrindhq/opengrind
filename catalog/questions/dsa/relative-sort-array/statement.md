You get two lists of integers, arr1 and arr2. Every value in arr2 is different from the others, and every value in arr2 also occurs somewhere in arr1.

Build a new list from arr1 with these rules:

- Values that occur in arr2 come first. They appear in the order they are listed in arr2, and each value keeps all of its copies from arr1.
- Values that do not occur in arr2 come after them, sorted from smallest to largest.

Return the new list.

## Constraints

- 1 <= arr1.length, arr2.length <= 1000
- 0 <= arr1[i], arr2[i] <= 1000
- The values in arr2 are distinct.
- Every value in arr2 occurs in arr1.
