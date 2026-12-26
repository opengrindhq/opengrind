## Add up each day

The amount climbs through a week, then drops back when the next week starts. So the first job is to know what any single day puts in.

The first day puts in 1. After that, two things raise the amount. Each week before a day adds 1, and so does each day before it in its own week. So a day puts in:

`weeks before it + days before it in its week + 1`

Dividing gives both numbers. Count the days from 0. Then `day // 7` is the weeks before it, and the remainder, `day % 7`, is the days before it in its week.

The picture below adds up nine days. Watch day 8, where a new week starts.

<figure data-figure="day-by-day"></figure>

It is correct because it follows the rule for every day. It takes one step per day, so O(n) time, and it keeps a few numbers, so O(1) space. With at most 1,000 days, that is fast enough.

### Two near misses

**Starting every week at 1.** This counts the days before a day in its week, but forgets the weeks before. The test `restart-trap` catches it: it returns 31, not 33.

<figure data-figure="restart"></figure>

**Never dropping back.** If day 8 puts in 8, the climb runs straight through the new week. The test `week-boundary` catches it. Its eight days should total 30, and this gives 36.

## Add many days in one step

The loop works out every day of a week, but the weeks are nearly the same. The picture below puts three of them side by side.

<figure data-figure="seven-more"></figure>

Every full week puts in 7 more than the week before. So a full week puts in 28, plus 7 for each week before it. All that is left is to count those extra sevens.

<figure data-figure="sevens"></figure>

So `weeks` full weeks put in `28 × weeks`, plus `7 × weeks × (weeks − 1) ÷ 2`.

Now divide `n` by 7 to get the full weeks and the leftover days. The leftover days are the start of one more week. Each puts in at least `weeks + 1`, and then they climb by 0, 1, 2 and so on. The same half rectangle adds up that climb: `days × (days − 1) ÷ 2`.

The picture below works out 18 days this way. Watch each part join the total.

<figure data-figure="by-formula"></figure>

### Why no day is missed

Every day is either in a full week or left over, never both. The first part covers all the full weeks, and the second covers every leftover day. If `n` is less than 7, there are no full weeks and the first part is 0. If 7 divides `n`, no day is left over and the second part is 0.

**The trap is the first leftover amount.** It is `weeks + 1`, not `weeks`. After two full weeks, day 15 opens week 3, so it puts in 3. Forgetting the 1 gives 65 for the second example, not 66.

### Cost

There are a few sums, however large `n` is. That is O(1) time and O(1) space. For 1,000 days the loop is just as good in practice. The formula would matter only if `n` were huge.

A sum of numbers that rise by the same step, like these, is called an arithmetic series.
