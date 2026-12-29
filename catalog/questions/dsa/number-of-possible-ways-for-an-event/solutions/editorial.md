## Try every placement

A performer can go on any stage, and the scores depend on who ended up together. It looks as if we must know every placement to count the scores.

So start by trying them all. For each placement, count the stages in use. Each band on them can get any of `y` scores, so the placement gives `y` multiplied by itself once per band.

The picture below does this for 2 performers, 3 stages and 2 scores. Watch the two colours: orange when A and B share a stage, blue when they don't.

<figure data-figure="every-placement"></figure>

It is correct, because every placement is visited once. But there are `x^n` of them, and counting the bands in one takes O(n) work. That is O(n · x^n) time and O(n) space. Even 15 performers on 15 stages are far too many.

## Split performers into bands, then assign stages and scores

Look back at the finished grid. Every orange box held the same number, and so did every blue one. Only the number of bands mattered, not who was in them or where they stood.

So don't visit placements. Take each number of bands `k` in turn and make three separate choices:

1. Split the performers into `k` bands.
2. Give each band its own stage.
3. Give each band a score.

Multiply the three counts, then add up over `k`.

### Splitting the performers

This is the hard count. Add the performers one at a time, and ask what the newest one does. The picture below adds D to A, B and C, to make two bands.

<figure data-figure="add-performer"></figure>

D either joins a band or starts one. With `k` bands wanted:

- **Joins:** the others already form `k` bands, and D picks one of them. That is `k` ways for each split.
- **Starts:** the others form `k - 1` bands, and D is alone. That is one way for each split.

These counts are called Stirling numbers of the second kind. The next picture fills them for 4 performers. Blue is the box for joining, and orange the box for starting.

<figure data-figure="fill-splits"></figure>

A row needs only the row before it, so the code keeps one list, `stirling`. It fills from right to left. Going left to right would read a number that already includes the new performer.

### Giving out stages and scores

The first band can take any of `x` stages, the next one `x - 1`, and so on. This shrinking product is called a falling factorial. Scores can repeat, so each band multiplies by the full `y`.

The picture below finishes the example with 3 stages and 2 scores.

<figure data-figure="add-up"></figure>

Stop at the smaller of `n` and `x`. More bands than stages can't be placed, and more bands than performers can't be formed.

### Why it's correct

Every event has one number of bands, one split, one stage for each band and one score for each band. So it is counted once, under its own `k`.

The trap is choosing `k` stages as a set. That says which stages are used, but not which band is on which. For 2 performers, 2 stages and 1 score it gives 3. The answer is 4, because A and B on separate stages can swap.

### Cost

The list is updated for `n` performers, with up to `n` numbers each time. That is O(n²) time, about half a million updates at the limits. The final sum adds at most `n` more steps. One list of `n + 1` counts makes O(n) space. Take the remainder after every multiplication, or the products pass 64 bits.
