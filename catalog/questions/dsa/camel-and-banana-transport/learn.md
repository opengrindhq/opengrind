## Pattern

Binary search on the answer, where checking one guess means walking the road back from the destination.

## Key insight

Once you know how many bananas must get past a km, the fewest trips that can drop them is always the cheapest. That fixes the number needed one km earlier, all the way back to the start. A larger count never needs less, so one try settles every count on one side of it.

## Questions that lead there

1. Show `question`. The camel takes one full load of 4 over one km, drops some and comes back. How many can it drop?
2. Would you carry every banana every time? Show `take-all`, then step to the first km. What did the fourth trip bring?
3. So how many should we leave behind? If that is hard to say, what could we choose instead?
4. Show `one-km`, one group at a time. Why does the last trip drop one more than the others?
5. To get 7 past a km with loads of 4, how many trips, and how many bananas eaten?
6. Now 3 should arrive. How many must be there one km before the end? Show `walk-back`, one km at a time, and let them work out each number first.
7. Why can't a fourth trip over a km, when three are enough, ever help?
8. How would you find the most that can arrive? Show `every-count`, then step through it.
9. Could a larger count ever need fewer bananas at the start? What does one failed try tell you about all the larger ones?
10. Show `halve-counts`, then step through it. Which counts does each try cross out, and why?

## Traps

- **Carrying everything.** Ask what the second trip costs, and what it brings. Let them run `take-all-trap`.
- **Forgetting the trips back.** Three trips out need two trips back, and each eats a banana. Let them run `mid-load-two-km`.
- **Rounding the trips down.** A part-load still needs a whole trip. Let them run `ten-by-six`.
- **Zero trips for the last banana.** One banana past a km still needs one trip. Let them run `one-banana-short`.
- **Dropping `capacity - 1` on every trip.** A trip that comes back must keep one more. Let them run `max-bananas-min-cap`.
- **Rounding the middle down.** With two counts left, the low one fitting changes nothing, and the loop never ends. Let them run `example-1`.

## Prerequisites

- Division that rounds up.
- Binary search on a sorted list.
