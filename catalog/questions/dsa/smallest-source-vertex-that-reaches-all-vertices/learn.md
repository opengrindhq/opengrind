## Pattern

One depth-first pass to find the only vertex worth checking, then a search over the reversed roads to find every vertex as good as it.

## Key insight

If any vertex reaches everything, the last vertex to finish in a full depth-first pass does too. Then the vertices that work are exactly those that can reach it.

## Questions that lead there

1. Show `question`. Which vertices reach all the others? Which is the smallest?
2. How would you check a single vertex?
3. How would you find the answer with no cleverness? Show `each-start`, then step through it. Which work is done again and again?
4. How many steps could that be with 100,000 vertices and 200,000 roads?
5. Now keep the visited vertices, and start a new walk only where nothing has been. Show `one-pass`, then step through it. When does a vertex leave the pile?
6. A walk ends and some vertices are still unvisited. Could any vertex in that walk reach everything?
7. So which walk must hold a vertex that reaches everything, if there is one? What can its start reach?
8. The pass always ends with a candidate. Does that mean it works? Show `check-fails`, then step through it.
9. Suppose the candidate passes. What else can you say about a vertex that can reach it?
10. How do you find all of those in one search? Show `walk-back`, then step through it.
11. The walks started at 0, then 1, and so on. Could a vertex smaller than the candidate still work? What if they had started in another order?

## Traps

- **Trusting the candidate without a check.** Ask: "What does the pass end with when there are no roads at all?" Let them run `no-road-trap`.
- **Following the roads forwards in the second search.** Ask whether we want what the candidate reaches, or what reaches it. Let them run `one-road-back`.
- **Looking for the one vertex with no road into it.** In a loop, every vertex has a road into it, and every one can still work. Let them run `loop-of-three`.
- **Starting the walks from the largest vertex and returning the candidate.** It works, but it may not be the smallest that does. Let them run `two-way-pair`.
- **Writing the pass with recursion.** A ring of 100,000 vertices needs 100,000 nested calls. Ask what happens to the call stack.

## Prerequisites

- Storing a graph as a list of neighbours for each vertex.
- Searching a graph from one vertex and marking what is visited.
- A stack: the last item put on is the first taken off.
