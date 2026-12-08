A sample of whole numbers from 0 to 255 is far too large to list, so it is described by counts. `count[v]` says how many times the value `v` appears in the sample. The sample holds `sum(count)` numbers in total.

Work out five statistics for the sample:

- minimum: the smallest value in the sample.
- maximum: the largest value in the sample.
- mean: add up every number and divide by how many numbers there are.
- median: the value sitting in the centre of the sorted sample. With an even number of values there are two central ones, and the answer is their midpoint.
- mode: the value that appears most often. There is only one such value.

Return `[minimum, maximum, mean, median, mode]` as floating-point numbers. A result within 0.00001 of the true value is accepted.

## Constraints

- `count.length == 256`
- `0 <= count[v] <= 10^9` for every `v`
- `1 <= sum(count) <= 10^9`
- The mode of the sample is unique.
