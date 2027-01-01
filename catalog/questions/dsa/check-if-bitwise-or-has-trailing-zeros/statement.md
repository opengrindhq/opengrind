You get a list `nums` of positive integers. Choose two or more elements from it. You can use each position at most once, but equal values at different positions may both be chosen.

Combine the chosen numbers with bitwise OR. In binary, the OR has a `1` in each place where at least one of the numbers has a `1`, and a `0` everywhere else.

Return `true` if some choice gives an OR whose binary form ends in `0`. Otherwise return `false`.

The picture shows one choice from the second example.

<figure data-figure="question"></figure>

## Constraints

- `2 <= nums.length <= 100`
- `1 <= nums[i] <= 100`
