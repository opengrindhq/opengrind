## Pattern

Walk the one route out of each start, write down the trip to every city on it, then compare the two rows of trips.

## Key insight

Each city has at most one road out, so a start has only one route. One walk along it gives the trip to every city that start can reach.

## Questions that lead there

1. Show `question`. Which cities can both starts reach, and what makes one of them better than another?
2. How would you test a single city? Show `each-city`, then step through it.
3. Look at the blue roads. What work is done again at every step?
4. How many different routes leave `node1`? How many walks does it take to measure every trip from it?
5. When can a walk stop? Show `two-walks`, then step through it.
6. At a city the walk has already written on, why keep the old number?
7. What does a `-1` left in a row tell you?
8. You now have two trips for each city. Which one decides, and how do you pick the winner? Show `scan`, then step through it.
9. What happens in that scan when two cities tie?
10. Could we return the first city on `node1`'s walk that `node2` also reaches? Show `first-shared`.

## Traps

- **Taking the first shared city.** Ask how far the second start had to go to get there. Let them run `loop-first-meet`.
- **Adding the two trips.** Two cities can have the same total and different longer trips. Let them run `sum-trap`.
- **Keeping the last city on a tie.** Ask what "less than or equal" does in the scan. Let them run `two-cycle-tie`.
- **Forgetting that a trip can be missing.** Ask what the larger of a real trip and minus one is. Let them run `split-chains`.
- **Never stopping on a loop.** Ask when the walk ends if the roads never run out. Let them run `reverse-ring`.

## Prerequisites

- Arrays indexed by city number.
- Following a chain of positions in a loop, and noticing a position met before.
- Keeping the best value seen in one pass.
