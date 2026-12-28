A sample holds whole numbers from 0 to 255, up to a billion of them. You are not given the numbers, only how often each one appears: `count[v]` is how many times the value `v` is in the sample.

<figure data-figure="question"></figure>

Return `[minimum, maximum, mean, median, mode]` as floating-point numbers:

- **minimum:** the smallest value in the sample.
- **maximum:** the largest value in the sample.
- **mean:** the sum of all the numbers, divided by how many numbers there are.
- **median:** the number in the centre of the sorted sample. When the sample has an even size there are two central numbers, and the median is their midpoint.
- **mode:** the value that appears most often. Only one value does.

An answer within 0.00001 of the true value is accepted.

## Constraints

- `count.length == 256`
- `0 <= count[v] <= 10^9` for every `v`
- `1 <= sum(count) <= 10^9`
- The mode of the sample is unique.
