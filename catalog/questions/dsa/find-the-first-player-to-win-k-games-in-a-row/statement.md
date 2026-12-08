A tournament has `n` contestants, labelled 0 to `n - 1`. Contestant `i` has the skill `skills[i]`, and every skill is different. You are also given a positive integer `k`.

Picture the contestants lined up, contestant 0 first. Each round, the two contestants at the head of the line face off. The one with the greater skill wins the round and takes the head spot (it stays there if it already held it). The other one is sent to the rear of the line.

A contestant who wins `k` consecutive rounds is the champion. Return the starting label of the champion.

## Constraints

- `n == skills.length`
- `2 <= n <= 10^5`
- `1 <= k <= 10^9`
- `1 <= skills[i] <= 10^6`
- All values in `skills` are different.
