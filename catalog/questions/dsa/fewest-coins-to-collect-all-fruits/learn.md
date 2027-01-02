## Pattern

Dynamic programming from the back, where each answer needs the smallest value in a range that only moves one way. A deque keeps that minimum ready.

## Key insight

After buying fruit `f`, the next purchase is at most fruit `2 * f + 1`, the first one that isn't free. So the cost from `f` is its price plus the smallest cost in that reach. A farther candidate that costs no less than a nearer one can be dropped for good.

## Questions that lead there

1. Show `question`. If we buy the tinted fruit, which fruits do we own now?
2. Which fruit must we buy, whatever the prices are? Why?
3. Could it be worth buying a fruit we already have for free?
4. We just bought fruit `f`. What is the last fruit that could be our next purchase?
5. If we knew the cheapest way to finish from every later fruit, how would we get it for this one?
6. So which fruit do we work out first? Show `scan`, then step through it. Ask for each sum before the box fills.
7. What does the box past the last fruit hold, and why?
8. Two neighbouring fruits scan nearly the same boxes. Which boxes come into reach, and which go out?
9. Fruit 4 costs less from here than fruit 5, and it is nearer. Can fruit 5 ever be the best pick again?
10. Show `line`, then step through it. At each drop, ask why that number can never win.
11. Why is the front always the cheapest?

## Traps

- **Jumping to the first fruit that isn't free.** Ask: "Could a fruit you already have be worth its price?" Let them run `forced-next-trap`.
- **Ending the reach at `2 * f`.** Ask which fruit is the first one not covered, and whether it can be bought next. Let them run `three-fruits`.
- **Choosing the next fruit by its price.** Ask what that fruit leaves still to pay. Let them run `rising-prices`.
- **Never letting the front go.** The end costs 0, so it would win every time. Ask when it is really in reach. Let them run `four-fruits`.

## Prerequisites

- Filling a list of answers where each one uses answers already known.
- A deque: adding and removing at both ends in constant time.
