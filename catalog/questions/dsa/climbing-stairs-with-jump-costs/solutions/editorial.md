## Try every climb, recursively

The hard part is that the cheapest jump now can spoil the next one. After a long jump, only a 1-step jump may follow. So no single jump is safe to pick.

Start simple and try every climb. From a stair, try each jump that is allowed and doesn't overshoot the top. Add its cost to the cheapest way on from where it lands, and keep the smallest sum. Each call needs two facts: the stair, and whether the last jump was long.

Step through the picture of the second example, with 4 stairs. Each line down is one jump, labelled with its size. A box under a long jump has at most one line below it. Watch how often stair 3 comes up.

<figure data-figure="climbs"></figure>

Every allowed climb is tried, so the smallest sum is right. But the same stairs are solved again and again. For 30 stairs this makes over 4 million calls.

Time is O(1.62^n) for `n` stairs, because each extra stair multiplies the number of calls by about 1.62. Space is O(n) for the call stack.

## Track arrivals by jump type

The tree repeats itself, so work out each stair once and write down its cost. The obvious way is one number for each stair: the least cost to stand on it. The picture below does that, on 4 stairs with costs 9, 1 and 9. Watch the last step.

<figure data-figure="one-cost"></figure>

It pays 2, but the answer is 18. The cost 1 for stair 2 was right. What it didn't say is that we got there by a long jump, so another long jump can't follow.

So keep two costs for each stair. One is the least cost when the last jump was 1 step. The other is the least cost when it was long. That is all the rule ever asks about the past.

- **Arriving by a 1-step jump:** it may follow anything. Take the cheaper of the two costs one stair down, and add `cost_one`.
- **Arriving by a long jump:** it may only follow a 1-step jump, or start from the ground. So read only the 1-step costs, two and three stairs down.

Step through the picture, which fills both rows for the first example. The orange box is the one we keep and add to, and a blue box is one we looked at but didn't need. A box in the lower row only ever reads the upper row, so two long jumps can never meet.

<figure data-figure="two-costs"></figure>

This is correct because every climb to a stair ends in one of these jumps. What comes before that jump is a climb to a lower stair, and its two costs are already final. The answer is the cheaper of the two costs for the top stair.

The ground needs care. Nothing was jumped yet, so a long jump may start there. Giving it cost 0 in the 1-step row does that. Without it, a 2-step staircase with costs 4, 1 and 9 gives 8, where one long jump costs 1.

Keeping the cheaper arrival and a note of its kind is still not enough. Staying on the dearer 1-step arrival can pay off, because it leaves a long jump open.

Solving each smaller question once and building on its answer is called dynamic programming. Here each stair has two states, one for each kind of last jump.

Each stair takes a fixed amount of work, so time is O(n). The two rows take O(n) space. Only the last three stairs are ever read, so six numbers would do.
