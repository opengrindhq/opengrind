## Pattern

Counting odd and even at each city, then dynamic programming over subsets. A state is the group of odd cities still to pair, stored as a bitmask.

## Key insight

A round trip uses an even number of roads at every city. So the cities with an odd count must be joined two by two with extra trips. The answer is all the roads once, plus the cheapest way to pair those cities.

## Questions that lead there

1. Show `question`. Which part of the total can no walk avoid?
2. When a walk passes through a city, how many of its roads does it use? What about the city where it starts and ends?
3. So which cities force the walk to use some road again? Show `count-roads`, then step through it.
4. Can the number of odd cities be odd? What does one road add to all the counts together?
5. Use one road again, between an odd city and an even one. What happens to the two counts?
6. How far must the extra trip go before nothing new is broken? Show `extra-trips` one stage at a time.
7. What should one extra trip between two cities cost? Is the direct road always the cheapest? Show `cheapest-routes`, then step through it.
8. Which cities would you pair first? Let them say the closest two. Show `closest-first`, then step through it.
9. What did the cheap first pair do to the cities that were left?
10. So we try every partner. Which city can we always start with, and why does that miss nothing?
11. After a pair is taken out, what must we remember about it to finish the rest?
12. Show `best-pairs`, then step through it. Stop at the group of all four. Where does each sum come from?
13. How could one number stand for a group, so it can index the table? Why is every smaller group ready in time?

## Traps

- **Pairing the closest two first.** Ask: "Who is left, and how far apart are they?" Let them run `closest-pair-trap`.
- **Using only direct roads between odd cities.** Ask whether an extra trip may pass through another city. Let them run `complete-four`.
- **Checking only the cities that have roads.** Ask what happens to a city with no road at all. Let them run `isolated-city`.
- **Returning -1 as soon as a city is odd.** Ask whether a road may be used twice. Let them run `example-2`.
- **Using every road twice.** It always gives a walk, but often a slow one. Let them run `two-triangles`.

## Prerequisites

- The cheapest route between every two cities with Floyd-Warshall.
- Setting and testing single bits of a number.
- Dynamic programming: solving small cases once and building on them.
