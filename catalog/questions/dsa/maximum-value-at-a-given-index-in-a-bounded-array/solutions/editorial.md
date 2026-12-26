## Linear search on the peak value

We want one value as large as possible, but it can't stand alone. Its neighbours must be nearly as large, and theirs too, and all of them use up `max_sum`.

So turn the question round. Fix the value at `index` and call it the peak, `v`. What is the smallest total a row with that peak can have? If even that is over `max_sum`, the peak is too high. If not, that row is a valid answer.

The picture below builds the row for a peak of 4.

<figure data-figure="cheapest-row"></figure>

On each side the values fall by 1 at every step. If they reach 1 before the end, they stay at 1.

We don't need to add these values one by one. The picture below adds up a whole slope at once.

<figure data-figure="one-slope"></figure>

A side with `c` places is one of two cases:

- **The slope reaches the end.** It holds `v - 1` down to `v - c`, so it adds up to `c × ((v - 1) + (v - c)) ÷ 2`.
- **The slope reaches 1 early.** The slope `v - 1` down to 1 adds up to `v × (v - 1) ÷ 2`. Each place left over adds 1.

The peak and its two sides give the total in constant time. The simplest search tries peaks 2, 3, 4 and so on, until one costs too much. The picture below runs it on the fourth example.

<figure data-figure="raise-peak"></figure>

It is correct, because no peak is skipped. But the answer can be as large as `max_sum`, which is a billion when `n` is 1. That is O(max_sum) time and O(1) space, which is too slow.

## Binary search on the peak value

Raising the peak never lowers any other value in the cheapest row, and the peak itself grows. So a higher peak always costs more. That makes one try settle many peaks:

- **It costs too much.** Every higher peak costs even more, so all of those are out too.
- **It fits.** No lower peak can be the largest, so those are out.

So try the middle peak of those left. Either way, about half of them go. This is called binary search on the answer.

The picture below runs it on the same example. Watch how many peaks each try crosses out.

<figure data-figure="halve-peaks"></figure>

### Why nothing is missed

A peak leaves the search for one of three reasons. It costs too much, a higher peak is known to fit, or it is saved in `ans` as the best so far. The largest peak that fits can only leave by being saved, and nothing replaces it after that.

### Three traps

**Forgetting the ones.** After a slope reaches 1, the places left still cost 1 each. With `n = 10`, `index = 0` and `max_sum = 19`, leaving them out gives 5. The answer is 4.

**Letting values reach 0.** With `n = 5`, `index = 2` and `max_sum = 5`, every value must be 1. A slope that runs on to 0 makes a peak of 2 look affordable.

**Overflow.** The products in the slope sums can pass 10^17. The C++ and Java code use 64-bit integers, and the JavaScript code uses `BigInt`.

### Cost

Each try takes constant time and removes about half of the peaks. That is O(log(max_sum)) time: at most 30 tries for a billion peaks. Only a few numbers are stored, so it is O(1) space.
