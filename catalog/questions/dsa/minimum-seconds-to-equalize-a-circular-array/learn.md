## Pattern

Group positions by value, then measure the distance between neighbouring positions in each group. On a circle, one more distance joins the last position to the first.

## Key insight

A value spreads one slot each way every second, so a stretch between two of its copies fills from both ends. It takes half its steps, rounded down. The widest stretch sets the time for that value, and the quickest value is the answer.

## Questions that lead there

1. Show `question`. Can the final value be one that isn't in the circle now? Why not?
2. So how could you find the answer by trying things out? What would that cost with 100,000 different values?
3. Pick one value. How far can it move in one second? How long does a given slot wait for it?
4. Show `spread`, first stage only. Which slot will get 30 last? Then step on and check.
5. Two copies are 4 steps apart. How long until everything between them is filled? What if they are 3 steps apart?
6. A value has several stretches. Which one decides when it is ready?
7. What do you need to store so that you can measure every stretch without walking through it?
8. Show `stretches`, then step through it. Before the first step, ask which stretch a left-to-right reading would miss.
9. The value 70 appears once. What does the formula for the join give, and is it right?
10. How many stretches are there in total, over all values?

## Traps

- **Missing the stretch across the join.** Measuring only from left to right gives 0 on `trap-paired-wrap`. Ask: "How does the last copy reach the slots after it?"
- **Rounding half the steps up.** This gives 3 on `five-different`, where the answer is 2. Ask them to draw a stretch of 3 steps and count the seconds.
- **Filling from one end only.** Counting every slot in the widest stretch gives 3 on `example-2`, where the answer is 2. Ask what the copy at the other end is doing meanwhile.
- **Giving a value that appears once no stretch at all.** Its time looks like 0 on `pair-different`, where the answer is 1. Ask how that single copy reaches the far side.
- **Trusting the value with the most copies.** On `example-4`, 30 and 50 both have three copies, but 30 needs 2 seconds and 50 needs 1. Ask what matters more than the count.

## Prerequisites

- Hash maps from a value to a list.
- Circular positions: slot 0 comes after slot `n - 1`.
- Rounding down in whole-number division.
