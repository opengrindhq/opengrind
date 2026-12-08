A triplet is a list of three whole numbers. You are given a list `triplets` of them, and a target triplet `[x, y, z]`.

In one move, pick two different positions `i` and `j`. Replace triplet `j` with a new triplet whose first number is the larger of the first numbers of triplet `i` and triplet `j`, whose second number is the larger of the second numbers, and whose third number is the larger of the third numbers. Triplet `i` does not change. You may make as many moves as you like, including none.

Return `true` if the target can be made to appear as one of the triplets, and `false` otherwise.

## Constraints

- `1 <= triplets.length <= 10^5`
- `triplets[i].length == 3` and `target.length == 3`
- `1 <= triplets[i][j], target[j] <= 1000`
