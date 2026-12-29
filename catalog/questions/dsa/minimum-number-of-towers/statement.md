You are given an array `arr` of cube sizes. Take the cubes one at a time, in array order. Place each cube on top of an existing tower, or start a new tower with it.

A cube can only go on a tower whose top cube is strictly larger than it. A cube of the same size can't hold it. Once placed, a cube never moves.

Return the smallest number of towers that can hold every cube.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 2000`
- `1 <= arr[i] <= 2000`
