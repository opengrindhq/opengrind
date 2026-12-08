Task `i` takes `durations[i]` time to run and has a deadline of `deadlines[i]`.

You run every task exactly once, one after another, starting at time zero. A task can't start until the previous one has finished. Its finish time is the sum of the durations of all tasks run up to and including it. Its reward is its deadline minus its finish time, so a reward can be negative.

Choose the order that gives the largest total reward, and return that total.

## Constraints

- `1 <= durations.length == deadlines.length <= 10^5`
- `1 <= durations[i] <= 10^5`
- `1 <= deadlines[i] <= 10^5`
