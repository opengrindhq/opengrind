## Pattern

A greedy walk along a row: settle the first hungry hamster, then never go back.

## Key insight

Everyone behind the first hungry hamster is already fed. A bucket after it can also feed the next hamster, while a bucket before it helps no one new. So the spot after is never worse.

## Questions that lead there

1. Show `question`. Which spots can hold a bucket that feeds one given hamster?
2. How many hamsters can one bucket feed?
3. How would you find the fewest buckets with no cleverness at all? How many sets of spots is that?
4. Go from the left and stop at the first hungry hamster. What do you know about everyone behind it? Show `which-side` with only its first row.
5. Show the second row. Who does a bucket before the hungry hamster reach?
6. Show the third row. Who does a bucket after it reach? Could that ever be the worse choice?
7. Now show `feed-row`, and step through it. Stop at hamster 2. Why does it cost nothing?
8. What if another hamster sits on the spot after? Show `no-room`, and step to the first bucket.
9. Keep stepping. What makes the last hamster impossible to feed? Could an earlier choice have saved it?
10. Would preferring the spot before work as well? Show `before-first`, then step through it.

## Traps

- **Taking the spot before first.** Ask who else that bucket feeds. Let them run `left-first-trap`.
- **Forgetting a bucket already placed.** Ask what the hamster at the far side of a bucket needs. Let them run `example-1`.
- **Putting a bucket on a hamster.** Ask what is already on that spot. Let them run `example-2`.
- **Reading before the start of the row.** Ask what comes before the first spot, and what a negative index reads in their language. Let them run `pair-with-no-room`.
- **Reading past the end of the row.** Ask what comes after the last hamster. Let them run `lone-hamster`.
- **Skipping a hamster that can't be fed.** Ask what the answer is when one hamster stays hungry. Let them run `example-4`.

## Prerequisites

- Strings and a single pass over them.
- Checking the items next to a position without running off either end.
