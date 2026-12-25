Job `i` has difficulty `difficulty[i]` and pays `profit[i]`. Worker `j` has ability `worker[j]`, and can do any job whose difficulty is at most that ability.

Each worker takes at most one job. Any number of workers can take the same job, and it pays each of them in full. A worker who can't do any job earns `0`.

<figure data-figure="question"></figure>

Return the largest total profit the workers can earn together.

The jobs and the workers come in any order, and values may repeat.

## Constraints

- `difficulty.length == profit.length`
- `1 <= difficulty.length, worker.length <= 10^4`
- `1 <= difficulty[i], profit[i], worker[j] <= 10^5`
