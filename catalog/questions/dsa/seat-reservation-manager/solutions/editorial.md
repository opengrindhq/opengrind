## Scan for the first free seat

Keep one taken flag per seat. On `reserve`, check seats 1, 2, 3 and so on, and take the first free one. That is the lowest free seat, so the answer is right. On `unreserve`, clear the flag.

The cost is the scan. When most seats are taken, `reserve` looks at nearly every seat before it finds a free one. Filling all 100,000 seats one after another scans about 5 × 10⁹ flags in total. Each call is O(n) time, and the flags take O(n) space.

## Min-heap of given-back seats, plus a counter

Every seat is either untouched or taken. The untouched seats are all the numbers from a counter onward, and every seat taken before has a number below that counter. So the lowest free seat is the smallest given-back seat when there is one, and the counter otherwise.

Keep the given-back seats in a min-heap, so the smallest is always on top. `reserve` pops the top if the heap is not empty. Otherwise it returns the counter and moves it on. `unreserve` pushes the seat onto the heap.

On a small run, `n = 4`: three reserves give 1, 2, 3, and the counter is now 4. Then `unreserve(3)` and `unreserve(1)` push 3 and 1. The next reserve pops 1, the one after pops 3, and the one after that takes the counter's 4.

Each call does one heap push or pop, so the time is O(log n). The heap never holds more than n seats, so the space is O(n).
