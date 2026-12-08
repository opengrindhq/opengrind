## Search outward from 0000, one turn at a time

Think of each code as a point. Two codes are joined when one dial turn takes you from one to the other. Each code has eight neighbours: each of the four dials can turn up or down by one. Dead ends are points you may not enter.

Start a queue with `0000` at zero turns. Take the code at the front, and look at its eight neighbours. Any neighbour that is not a dead end and has not been reached yet gets one more turn than the code it came from, and joins the back of the queue. Stop when the target comes off the front. Its turn count is the answer. If the queue empties first, the target cannot be reached, and the answer is -1.

Visiting codes in the order they are queued means every code is reached by a route with the fewest turns, because each step costs exactly one turn. A code is marked as reached when it is queued, so it enters the queue once.

On the first example, `deadends = ["0010", "0100"]` and `target = "0002"`:

| Code taken from the front | Turns so far | New codes queued (one turn more) | Dead ends skipped |
|---|---|---|---|
| 0000 | 0 | 1000, 9000, 0900, 0090, 0001, 0009 | 0010, 0100 |
| 1000, 9000, 0900, 0090 (in turn) | 1 | their own new neighbours; none is the target | none |
| 0001 | 1 | 0002, and its other new neighbours | none |

The target 0002 is queued with 2 turns, so the answer is 2.

A priority queue ordered by turn count gives the same answer, since it always takes the cheapest code first. It does extra work to keep that order, O(S log S), when every turn costs the same.

The search visits at most 10,000 codes, and each one has eight neighbours. That is a fixed amount of work, so the time is O(S + D), where D is the number of dead ends loaded into a set.
