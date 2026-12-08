## Drive the circle from every start

For each stop, drive the full lap. Add the fuel at each stop, take off the cost of the leg, and stop as soon as the tank goes negative. The first start that finishes the lap is the answer, and if none does, the answer is -1.

This is correct and easy to check, but each start may drive almost the whole circle before it fails. With 100,000 stops that is about five billion steps in the worst case: O(n²).

## One pass, resetting the start when the tank runs dry

Walk the circle once, keeping the fuel left since the current start. Suppose the tank goes negative at stop `i`. Then no stop from the candidate start up to `i` can begin the lap. Each of them reaches stop `i` with no more fuel than the candidate had, so each runs dry there too. The next stop becomes the new candidate with an empty tank.

A reset does not prove the lap works, so after the walk, compare the total fuel with the total cost. If the total is short, no start works.

On `gas = [4, 0, 6, 2]` and `cost = [3, 2, 5, 1]`, the step at each stop is fuel minus cost:

| Stop | Step | Tank | Action |
|---|---|---|---|
| 0 | 4 - 3 = 1 | 1 | none |
| 1 | 0 - 2 = -2 | -1 | reset: candidate becomes stop 2 |
| 2 | 6 - 5 = 1 | 1 | none |
| 3 | 2 - 1 = 1 | 2 | none |

The total is 1, which is not negative, so the answer is `2`.

The time is O(n) and the space is O(1).
