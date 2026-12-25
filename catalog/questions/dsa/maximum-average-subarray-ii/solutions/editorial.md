## Try every run

The best run can be any length from `k` up, so we can't slide one window of a fixed size and stop there. In the fourth example `k` is 3, but the best run has four numbers.

The simplest way is to measure every run. Keep running totals, where each total adds one more number. Then a run's sum is one total minus an earlier one, and its average is that sum divided by its length.

The picture below fills in the average of every run that is long enough. Watch where the best one lands.

<figure data-figure="every-run"></figure>

No run is skipped, so the answer is right. But `n` numbers have about n²/2 runs. At 10,000 numbers that is up to 50 million averages. It takes O(n²) time, and O(n) space for the totals.

## Binary search on the answer

Averages are hard to compare in bulk, because every run divides by its own length. So turn the question round. Pick a value and ask: does any run average at least this much?

That question needs no division. The picture below tries a guess of 5 on one run.

<figure data-figure="above-below"></figure>

Take the guess from every number. A run averages at least the guess exactly when what is left of it adds up to zero or more.

### Test one guess

Now we need the biggest sum of any run with `k` or more numbers. Build running totals of the amounts left. For each end, the biggest sum comes from the lowest total at least `k` places back. One variable, `lowest`, remembers it as the end moves on.

The picture below tests three guesses this way. Watch the blue total. It only changes when a lower one comes far enough back.

<figure data-figure="test-guess"></figure>

Each guess takes one walk along the list, not a search through every run.

### Close in on the answer

A yes means the best average is the guess or higher. A no means it is lower. Either way, one test settles half of the range.

So start with the range from the smallest number to the biggest, since no average lies outside it. Guess the middle, keep the half that can still hold the answer, and repeat.

<figure data-figure="close-in"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### When to stop

The answer can be a fraction, so the two ends never have to meet. The range starts at most 20,000 wide. About 31 halvings bring it under 0.00001, and the code runs 60 to be safe.

The number of rounds has nothing to do with the length of the list. About log2(n) rounds is only three here. That stops at 5 on the fourth example, where the answer is 5.25.

### Why nothing is missed

`lo` always holds an average that some run reaches, or the smallest number, which every run reaches. No run reaches `hi`, unless `hi` is still the biggest number. So the best average stays between them, and both close in on it.

### Traps

- **Only runs of exactly `k`.** On `nums = [9, 8, 9, 8, 9]` with `k = 2`, pairs average 8.5. The run 9, 8, 9 averages about 8.67.
- **A start one place too close.** The start must be at total `i - k`, not `i - k + 1`. On `nums = [10, 10, 0, 0, 0]` with `k = 3`, that slip accepts the pair 10, 10 and returns 10. The answer is about 6.67.

### Cost

Each guess reads the list a fixed number of times, so it is O(n). The number of guesses is about log2 of V, where V is the range of values divided by the allowed error. That gives O(n log V) time. The running totals take O(n) space.
