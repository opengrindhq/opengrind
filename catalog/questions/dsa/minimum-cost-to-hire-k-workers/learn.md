## Pattern

Sort by one value so it only rises, and keep the k smallest of the other value in a max-heap.

## Key insight

The highest rate in a group sets everyone's pay. Take the workers from the lowest rate up, and each new one's rate suits everyone met before. Then only quality matters, so when the group is too big, the largest quality leaves.

## Questions that lead there

1. Show `question`. If two workers are in one group, how does one's pay depend on the other's?
2. What is the least each worker takes per unit of quality? Which member's rate must the whole group be paid at?
3. Fix that rate. Which workers accept it, and which `k` of them cost least? Show `each-rate`, then step through it.
4. At rate 3, the worker who sets the rate isn't hired. Why does that do no harm?
5. How much work is that for 10,000 workers? What is done again on every turn?
6. If the rate only rises, who can stop accepting it? Who is new?
7. The group grows to `k + 1`. Who should leave, and could we ever want them back? Show `rising-rate`, then step through it.
8. The rate went up at step 4, so why did the cost go down?
9. Which structure hands you the largest quality each time?

## Traps

- **Stopping at the first k by rate.** Ask: "Could a worker with a higher rate but a tiny quality make the group cheaper?" Let them run `first-k-trap`.
- **Dropping the smallest quality.** Ask which member costs the most at a fixed rate. Let them run `min-heap-trap`.
- **Dropping the worker with the highest rate.** They set the rate at that moment, but the choice of who to keep depends only on quality. Ask what the group pays for each member.
- **Working out a cost too early.** With fewer than k workers there is no group yet. Let them run `hire-everyone`.

## Prerequisites

- Sorting by a computed value.
- Heaps, and what a max-heap keeps in front.
- Proportions: pay as rate times quality.
