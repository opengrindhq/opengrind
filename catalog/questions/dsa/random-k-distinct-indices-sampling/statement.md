Choose a count `k` at random from `low` to `high`, both included, with each value equally likely. Then return `k` different indices taken from `0` to `11`, chosen at random. No index may appear twice, and the order of the answer does not matter. Each run can give a different answer. The tests check only that the answer is valid: its length is between `low` and `high`, and its indices are all different and between `0` and `11`. They cannot check that the choices are random or equally likely, so that part is up to you. The time bound below is also not measured by the tests.

## Constraints

- `0 <= low <= high <= 12`
- Aim for about `O(k + 12)` time: each pick should cost constant work.
