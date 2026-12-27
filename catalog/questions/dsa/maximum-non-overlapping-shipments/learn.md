## Pattern

Fix where a piece ends, find the shortest valid piece for each end, then take pieces greedily from left to right. A monotonic stack finds each start.

## Key insight

Every valid shipment with the same last parcel contains the shortest one, which starts at the nearest heavier parcel. So only the shortest one matters. Taking the one that ends first leaves the most room for the rest.

## Questions that lead there

1. Show `question`. Which shipments of two parcels are valid here?
2. Can a shipment of one parcel be valid? Why not?
3. How many shipments are there to try in a row of 100,000 parcels?
4. Fix the last parcel. What must be true of the parcels before it?
5. Several shipments may be valid with that last parcel. Which one leaves the most room for others, and where does it start?
6. Go through the last parcels from left to right. When can you take a shipment? Show `pick-shipments`, then step through it.
7. At position 2 the whole column is crossed out. Ask for the reason for each cell.
8. Why can't it hurt to take the shipment that ends first?
9. How would you find the nearest heavier parcel without walking back each time? Show `nearest-heavier`, then step through it.
10. Why can position 1 come off the stack for good when the 7 arrives?
11. Look at the taken shipments. How long is each one? Could you do without the stack?

## Traps

- **Counting an equal weight as heavier.** Ask: "Is 5 lighter than 5?" Let them run `all-equal`, then step through the picture of four equal weights.
- **Letting two shipments share a parcel.** A shipment that starts on the parcel where the last one ended uses that parcel twice. Ask what the check must compare. Let them run `decreasing`.
- **Taking the longest shipment.** Starting at the earliest heavier parcel uses up the room others need. Let them run `shortest-wins`.
- **Calling it quadratic.** There is a loop inside a loop. Ask how many times one position can come off the stack.

## Prerequisites

- Using a stack: push, pop and look at the top.
- Walking an array while keeping something from earlier items.
- Saying why a greedy choice is safe, at least informally.
