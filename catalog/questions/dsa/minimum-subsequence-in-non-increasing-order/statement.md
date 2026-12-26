You are given a list of positive whole numbers, `nums`. Pick some of them to keep. The numbers you leave out are the rest.

A pick wins when the sum of the kept numbers is strictly greater than the sum of the rest. A tie is not a win.

Return a winning pick with as few numbers as possible. If several winning picks have that same smallest size, return the one with the largest sum. List its numbers in non-increasing order, so the largest comes first.

Equal numbers count separately: a value that appears twice can be kept twice. Keeping every number is allowed, and the rest then adds up to 0.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 500`
- `1 <= nums[i] <= 100`
