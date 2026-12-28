## Split the digits, then read each side

The digits are all there, in order. What's lost is one comma and maybe a point in each number. Zeros decide where they can go back.

The simplest way is to write out every full pair: every place for the comma, with every place for both points. Then check both numbers in each pair. That works, but it checks the same `x` again for every `y` beside it.

Once the comma is placed, the two sides have nothing to do with each other. So read each side on its own, keep the ways that follow the rules, and only then pair them up.

### Read one part

A part with 3 digits can be written in only 3 ways: with no point, or with a point in one of its 2 gaps. Each way needs at most two checks:

- **The front:** the digits before the point, or the whole part if there is no point. They may start with `0` only when they are exactly `0`.
- **The end:** if there is a point, the last digit can't be `0`.

The picture below reads every part of `(0102)`. Watch the red zeros. Only the front and the end ever break a rule, never a zero in the middle.

<figure data-figure="read-parts"></figure>

So a zero at an edge of a longer part leaves few choices. A zero in front leaves one place for the point: right after it, as in `0.1`. A zero at the end allows no point at all: `10` can only be read as `10`, since `1.0` is out. The row for `010` has both, so it can't be read in any way.

### Pair the two sides

Any way to read `x` goes with any way to read `y`. Take `(4321)` with the comma in the middle. Each side can be read in 2 ways, so this one split gives 2 × 2 = 4 pairs.

<figure data-figure="pair-up"></figure>

Do this for every place the comma can go. The picture below runs it on `(0102)`, using the ways kept above. Look at the last split: one side has no way to be read, so the split adds nothing.

<figure data-figure="every-split"></figure>

### Why nothing is missed or repeated

Every valid pair has its comma in some gap, and we try them all. Each number has no point or a point in one gap, and we try those too. We drop a number only when it breaks a rule. No pair comes out twice, because two different choices put the comma or a point in a different place.

Three slips break it:

- **Forgetting the end rule.** On `(102)`, the answer would also hold `(1.0, 2)`.
- **Forgetting the front rule.** On `(201)`, it would also hold `(2, 01)`.
- **Banning every number that starts with `0`.** `0` and `0.05` are fine. On `(0005)`, this ban loses the only answer, `(0, 0.05)`.

### Cost

Say there are `n` digits. The comma has `n - 1` places. For each, a side has at most `n` ways to be read, so there are O(n³) pairs at most. Writing one pair takes O(n) steps. That is O(n⁴) time, and O(n⁴) space for the answers.

Here `n` is at most 10. Ten digits with no zeros give 165 pairs, the most possible. Any method must write every pair it returns, so when most pairs are valid, none can do much better.
