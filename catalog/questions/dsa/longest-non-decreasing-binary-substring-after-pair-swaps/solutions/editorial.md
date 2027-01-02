## Build the run from every start

Each pair can be decided on its own, but the choices still pull on each other. One order helps the run before the pair. The other may start a better run after it.

Trying every combination doubles the work with each pair. But if we fix where the run starts, the choices become easy.

Walk forward from the start. While the run is all `0`s, a pair with one `0` and one `1` goes in as `01`, so both characters fit. Once the run has a `1`, only the pair's `1` fits, and its `0` ends the run. If the start is the second position of such a pair, begin with the `0`, because anything can follow it.

The picture below uses the last example, `0100101101`. Each step builds one row. Compare the rows as they fill.

<figure data-figure="every-start"></figure>

It is correct, because every start gets its best run. But neighbouring rows rebuild almost the same stretch. A string of 200,000 `1`s makes this add about 20 billion characters. That is O(n²) time, and O(n) space for the run being built.

## Scan pairs keeping two running bests

It is tempting to fix the order of every mixed pair first. Writing each one as `01` looks safe, since no pair then goes down. The picture below measures the runs after that rule.

<figure data-figure="zero-first"></figure>

It finds 6, but the answer is 8. As `10`, the first pair puts its `0` next to the zeros after it. So we can't choose a pair's order before seeing what follows.

We don't have to choose. All that matters to the next pair is the last character of the run and its length. Two runs with the same last character can be followed by exactly the same things, so only the longer one is worth keeping.

That leaves two numbers after each pair:

- `zeros`, the longest run that ends there in a `0`. Such a run is all `0`s.
- `ones`, the longest run that ends there in a `1`.

Each kind of pair updates them in its own way:

- **`00`** adds 2 to `zeros`. No run can end in `1`, so `ones` is 0.
- **`11`** can follow either run, so `ones` becomes the longer one plus 2. Now `zeros` is 0.
- **A mixed pair** gives both. As `01` it follows the zeros, so `ones` is the old `zeros` plus 2. As `10` its `0` starts afresh, so `zeros` is 1.

A mixed pair has one more result. As `10`, its `1` can join the longer run before the `0` ends it. That run stops inside the pair, one character longer than it was.

The picture below carries both runs along. Watch the first pair: the shorter of its two runs is the one that grows into the answer.

<figure data-figure="two-runs"></figure>

Keeping the best result for each ending and building the next from it is called dynamic programming. With a fixed set of endings, here two, it is also called a state machine.

### Why nothing is missed

A run ends either at the end of a pair or inside one. The two numbers cover the first kind, for both endings and both orders. The `inside` value covers the second. If both characters of the pair are equal, a run that fits the first also fits the second, so stopping inside never helps.

The easy mistake is to leave `inside` out and check only after whole pairs. On `1110` that returns 2, but the answer is 3: the pair `11`, then the `1` of the next pair.

### Cost

Each pair takes a few comparisons and additions, so the scan is O(n) time. It stores only the two lengths and the best so far, so it is O(1) space.
