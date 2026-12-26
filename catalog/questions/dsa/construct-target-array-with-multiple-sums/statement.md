You start with an array of `n` ones. One move does this:

- Add up all the values in the array right now. Call the sum `x`.
- Pick any one position and set its value to `x`.

You may make as many moves as you like, including none. Given an array `target` of `n` positive integers, return `true` if the moves can turn the ones into exactly `target`, position by position. Return `false` otherwise.

The picture below shows the ones and the target of the first example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 5 * 10^4`
- `1 <= target[i] <= 10^9`
