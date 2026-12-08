You are given the cubes in an array `arr`, in a fixed order. Process the cubes one at a time, in the given order. For each cube, either place it on top of an existing tower, or start a new tower. A cube can only go on a tower whose top cube is strictly larger than it, so the cubes in each tower get smaller going up.

Return the minimum number of towers needed to place every cube.

## Constraints

- `1 <= arr.length <= 2000`
- `1 <= arr[i] <= 2000`
