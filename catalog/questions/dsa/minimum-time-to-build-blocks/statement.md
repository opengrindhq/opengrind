You are running a building project with workers. Each block needs exactly one worker, and that worker stays on it until the block is finished.

The blocks are given as `blocks`, where `blocks[i]` is the time needed to build block `i`. The project starts with one worker. A worker does one of two things: it splits into two workers, or it builds one block and then goes home. A split takes `split` time for that worker before its two new workers can start. Several workers may split at the same time, and each split costs `split`.

Return the minimum total time needed to build all the blocks.

## Constraints

- `1 <= blocks.length <= 10^5`
- `1 <= blocks[i] <= 10^5`
- `1 <= split <= 10^5`
