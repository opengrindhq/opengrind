## Pattern

One walk over a tree from its root, crossing every link whatever its direction, and reading the direction as you cross.

## Key insight

The road you enter a city by is on its only route back to the capital. If its arrow points the way you walked, it must be turned. If it points back, it is already right.

## Questions that lead there

1. Show `question`. Which roads already help someone reach city 0?
2. The road from 5 to 4 doesn't touch the capital. Is it right or wrong, and how can you tell?
3. Take one road out. What happens to the cities, given that there are no loops?
4. On which side must that road start? Show `cut-each`, then step through it.
5. How many searches is that for 50,000 cities?
6. Could one walk from the capital judge every road? Try following the arrows. Show `arrows-only`, then step through it.
7. The walk was blocked by a road that is already right. What should we let the walk do?
8. You cross a road into a new city, and its arrow points the way you walk. Can that city use it to get back? What if the arrow points at you?
9. How would you store a road so the walk can cross it both ways and still know its arrow?
10. Show `walk`, then step through it. How many times is each road looked at, and when does it count?

## Traps

- **Following only the arrows.** Ask: "What can the walk reach when the only road at the capital points in?" Let them run `trap-chain`.
- **Counting every road that doesn't end at the capital.** Ask: "Can city 2 already get home through city 1?" Let them run `trap-inbound`.
- **Charging the wrong direction.** Ask: "You crossed with the arrow. Can the new city come back along it?" Let them run `star-all-away`.
- **Forgetting which cities were seen.** Every road is stored from both ends. Ask what stops the walk from going back and forth.

## Prerequisites

- Storing a graph as a list of neighbours for each city.
- A breadth-first or depth-first walk that marks what it has seen.
