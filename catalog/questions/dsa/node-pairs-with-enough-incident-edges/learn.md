## Pattern

Count with a simple sum that is wrong for a few pairs, then correct only those pairs. The count itself sorts the numbers and moves two ends inward.

## Key insight

A pair's load is the sum of its two road counts, minus the roads they share. Only joined pairs share roads, and there are at most as many of those as roads. So count every pair by its plain sum with one sweep over the sorted road counts. Then remove the joined pairs whose plain sum is above the query but whose load is not.

## Questions that lead there

1. Show `question`. How many roads touch junction 1? How many touch junction 3?
2. How many roads touch 1, 3 or both? Why is it not 5 + 2?
3. How would you answer a query with no cleverness at all? Show `every-pair`, then step through it.
4. How many pairs do 20,000 junctions make? And what do 20 queries do to that?
5. For which pairs is the plain sum of the road counts already the load?
6. Forget shared roads for a moment. Show `sweep` and step to its first sum. It is above the query, and lo is the smallest partner hi has. What about hi's other partners?
7. Step once more. This sum is not above the query. Can lo be in any other pair that counts?
8. Step to the end. The sweep counted 5 pairs. Why is that more than the answer?
9. Can the sweep ever miss a pair that should count?
10. Show `joined-pairs` and step through it. Which rows did the sweep get wrong, and how do the colours show it?
11. With 100,000 joined pairs and 20 queries, do we need to know which pairs are wrong, or only how many?
12. Show `take-away`, then step through it. Why does taking one count from the other give the number of mistakes?

## Traps

- **Stopping at the plain sum.** Ask: "How many times is the road between them in that sum?" Let them run `star-with-hub`.
- **Taking off one road for every joined pair.** Ask: "What if four roads join the same two junctions?" Let them run `parallel-roads`.
- **Treating a road from 2 to 1 as a different pair from 1 to 2.** Ask: "Are those two roads shared by the same junctions?" Let them run `five-junctions`.
- **Removing every joined pair whose load is not above the query.** Ask: "Did the sweep count that pair in the first place?" Let them run `mixed-small`.
- **Counting a load equal to the query.** Ask: "Is 3 more than 3?" Let them run `triangle-equal`.
- **Leaving out junctions with no roads.** Ask: "Can a junction with no roads be in a pair that counts?" Let them run `isolated-tail`.

## Prerequisites

- Counting how many edges touch each node of a graph.
- Two pointers moving inward over a sorted array.
- Binary search for how many values in a sorted array are above a number.
- A hash map with a pair as its key.
