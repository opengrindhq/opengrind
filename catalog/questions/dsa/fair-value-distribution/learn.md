## Pattern

Greedy on two sorted lists: settle the scores from lowest to highest, with one marker that only moves up the values.

## Key insight

A value passed over for one score sits below the value that score gets. Every higher score needs more than that, so the marker never goes back.

## Questions that lead there

1. Show `question`. Two players have score 20. What does that say about the value they get?
2. So what should we count before giving anything out?
3. Which score would you settle first, and why not the highest?
4. Which value should it get? What goes wrong if it gets a bigger one?
5. How would you find the value for the next score with no cleverness at all? Show `whole-pool`, then step through it.
6. How many cells is that for 100,000 scores and 100,000 values? Which of those reads were a waste?
7. Now sort the values. Show `sweep` and step to the first skipped value, 5. Could score 30 or 40 ever want that 5?
8. Score 30 gets 9, and two 9s are left over. Can score 40, with two players, have them?
9. So where does the marker go after each step? Step through the rest of `sweep`.
10. What if a score has no value left? Show `runs-out`. Would a different choice earlier have helped?

## Traps

- **Giving a leftover copy to a higher score.** Ask: "Is 5 strictly greater than 5?" Let them run `equal-reward-trap`.
- **Forgetting to check the copies.** Taking the next value up gives two players an item that exists once. Let them run `example-4`.
- **Settling scores in the order they are listed.** The higher score goes first, and the lower one can end up with a bigger value than it. Let them run `example-2`.
- **Returning one value per score.** The answer has one value per player, in the order the players are listed. Let them run `example-1`.

## Prerequisites

- Counting how often each item appears in a list.
- Sorting, and walking two sorted lists together.
- Saying why a greedy choice is safe.
