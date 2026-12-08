## Pattern

Keep going as far as you can for free. Only when you are stuck, pay for the best option you have already passed.

## Key insight

The car only needs to refuel when it cannot reach the next place. At that moment, the best station to use is the biggest one already passed, because it stays available no matter how far the car has come. Taking it can never be worse than taking a smaller one.

## Questions that lead there

1. Starting with the fuel you have, how far can you get without refuelling?
2. When you run short, which stations have you already driven past?
3. Does it matter which of those stations you pick now, as long as you pick one?
4. If you pick a small station now, what might you wish you had picked later?
5. What is the fewest number of stops you can make if you always take the biggest station you have passed?
6. What if the car arrives at a station with exactly no fuel? Is it stuck?

## Traps

- **Taking the oldest station.** Ask: "Which station did you pass first? Is that the one you want?" Let them run `oldest-first-trap`.
- **Treating an empty tank as stuck.** Ask whether the car can refuel at a station it reaches with nothing left. Let them run `empty-tank-arrival`.

## Prerequisites

- A max-heap, or any structure that gives the biggest item quickly.
- A running total that you update as you move along a list.
- Why a greedy choice is safe, at least informally: swapping it for another choice never helps.
