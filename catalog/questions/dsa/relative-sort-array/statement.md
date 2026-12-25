You get two lists of integers, `arr1` and `arr2`. A value may repeat in `arr1`. The values in `arr2` are all different, and each one also occurs in `arr1`.

Return a new list with every number of `arr1`, in this order:

- First, the values that occur in `arr2`, in the order `arr2` lists them. Each value keeps all its copies from `arr1`.
- Then the values that do not occur in `arr2`, from smallest to largest. They also keep all their copies.

<figure data-figure="question"></figure>

## Constraints

- 1 <= arr1.length, arr2.length <= 1000
- 0 <= arr1[i], arr2[i] <= 1000
- The values in `arr2` are distinct.
- Every value in `arr2` occurs in `arr1`.
