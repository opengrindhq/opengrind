## List every good subsequence

Even a short array can hold a huge number of good subsequences. We need the sum of every one, without missing any or counting one twice.

The simplest way is to build them all, from left to right. Take a new number `x`. It can stand alone. It can also go on the end of any good subsequence whose last number is `x - 1` or `x + 1`.

The old ones stay in the list, because a later number may still follow them. Equal numbers at different positions make different subsequences, so nothing is dropped as a repeat.

The picture below runs this on the first example. Watch how many new ones the last 4 makes.

<figure data-figure="list-all"></figure>

This is correct, because each good subsequence is made exactly once, when its last number is read. But the list grows too fast. Twenty numbers that take turns between 4 and 5 hold 28,655 good subsequences. Forty hold over 430 million. In the worst case this takes O(2^n · n) time and space.

## Totals by the value a subsequence ends with

Look at what decides whether `x` can follow a subsequence. It is only the last number. So all subsequences with the same last number are joined together, or left alone together.

The picture below is the same run, with one row for what each number made. Watch the blue rows: `x` never joins half of one.

<figure data-figure="whole-rows"></figure>

So we never need the subsequences in a row. We need how many there are, and what they add up to. Each one that `x` joins keeps its old sum and gains one `x`. If `k` subsequences total `t`, the longer ones total `t + x × k`.

Two rows that end in the same value can share one count and one total. So we keep a pair for each value, and `x` reads just the two pairs beside its own.

<figure data-figure="value-totals"></figure>

The new count and total go on top of the ones already stored for `x`. The older subsequences that end in `x` still count, and a later number can join them too. Building each answer from smaller answers we have saved is called dynamic programming.

### Why nothing is missed or counted twice

Take any good subsequence that ends at this `x`. Either it is `x` alone, or taking `x` off leaves a good subsequence that ends in `x - 1` or `x + 1`. That shorter one came earlier, so it is already in one of the two pairs. Each longer one comes from a different shorter one, so none is counted twice.

The near-miss is adding `x` once to each side's total. The picture below runs that slip on the same example. It stays hidden until two subsequences end in one value.

<figure data-figure="added-once"></figure>

Another slip is to join only the value one below. On `[2, 1]` that misses 2 then 1, and returns 3 instead of 6.

### Cost

Each number reads two pairs and updates one, so the loop takes O(n) time. The arrays of counts and totals need a cell for every value up to the largest, `V`. That makes O(n + V) time and O(V) space.

The code stores value `v` in cell `v + 1`. So a new number 0 has a cell below it, which always holds 0.

The counts and totals grow very fast. Take each one modulo `10^9 + 7` as it is stored. Only additions and multiplications are used, so this never changes the final result.
