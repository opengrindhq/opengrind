You have an array `nums` of positive integers, and values may repeat. Play the following game, starting with a score of 0.

Pick the smallest value that is still unmarked. If several unmarked positions hold that value, pick the one that comes first. Add the picked value to your score. Then mark the picked position, along with the position directly to its left and the position directly to its right, when those exist. Marking a marked position again changes nothing. Keep going until every position is marked.

<figure data-figure="question"></figure>

Return the final score.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^6`
