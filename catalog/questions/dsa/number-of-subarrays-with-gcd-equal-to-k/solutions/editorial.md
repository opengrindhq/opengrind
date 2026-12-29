## Check the GCD of every run

A run's GCD depends on all of its numbers, and one new number can change it. So we can't tell at a glance which runs have GCD `k`. The simplest way is to work out every one.

Pick a start `i`. Make the run one number longer at a time, and keep its GCD in `g`. We never go back over the run, because the GCD of the longer run is the GCD of `g` and the new number. When `g` equals `k`, add one to `total`. Then move to the next start.

The picture below does this for `[4, 12, 6, 18]` with `k = 6`. The grid has a cell for every run, and the runs that count turn green.

<figure data-figure="every-run"></figure>

Starting `g` at 0 is safe, because the GCD of 0 and a number is that number.

An array of `n` numbers has `n × (n + 1) / 2` runs. For 1,000 numbers that is 500,500, which is fast enough here. Each GCD takes at most about log V steps, where V is the largest value, so the time is O(n² log V). The space is O(1). But most cells repeat a value found nearby, and a longer array would make that repeated work too slow.

## Track the GCDs of the runs ending at each index

Look at one column of that grid: all the runs that end at the same number. Read the last column from the bottom up, and the GCDs are 18, 6, 6 and 2. The picture below splits each one into its prime factors.

<figure data-figure="lost-factors"></figure>

**Making a run longer can only take factors away from its GCD.** So the GCD either stays the same or falls to half or less. A value up to 10⁹ can halve only 29 times before it reaches 1. However many runs end at a number, they have at most 30 different GCDs.

So we don't need the runs one by one. We keep a map, `running`, from each GCD to how many of those runs have it. When the next number `x` arrives, a run that ends at `x` is one of two things:

- a run that ended one place earlier, with `x` added: its GCD `g` becomes the GCD of `g` and `x`
- `x` alone, with GCD `x`

Build a new map from those, adding the counts when two GCDs become equal. Then add the count stored for `k` to `total`.

The picture below runs this on the same array. Watch the 6 arrive: two runs now share GCD 6, and one entry holds both.

<figure data-figure="carry-counts"></figure>

### Why no run is missed or counted twice

Every run has exactly one end, so it is counted once, when we reach that end. Sharing an entry is safe. Two runs that end here with equal GCDs will still have equal GCDs after any later number joins both.

Two slips break it:

- **Counting every run whose numbers are all multiples of `k`.** On `[2, 4]` with `k = 2`, that also counts `[4]`, whose GCD is 4. It returns 3, and the answer is 2.
- **Adding `k`'s count before `x` alone is in the new map.** On `[7]` with `k = 7`, that returns 0. The answer is 1.

### Cost

Each of the `n` numbers is joined to at most 30 kept GCDs, about log V of them. Each GCD takes at most about log V steps, so the time is O(n log² V). For 1,000 numbers that is at most 30,000 GCDs, not 500,500. The two maps hold only the GCDs for one position each, so the space is O(log V).
