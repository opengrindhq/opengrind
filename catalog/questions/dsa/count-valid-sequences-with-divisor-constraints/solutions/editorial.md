## Try every value

An unknown entry looks free, but it isn't. The value at position 4 decides the value at position 2. So we can't just multiply the number of values each position may hold.

The plain way is to build every list. Fill the positions from left to right. At each position, try every value it may hold. Keep a value only if it leaves the right remainder for every earlier position that divides this one. Each time the list is full, count one.

The picture below does this on the first example. Watch position 4: it may hold four values, but only two fit each time.

<figure data-figure="tries"></figure>

This is correct, because each nice list is reached exactly once. The trouble is how many there are. Twelve unknown entries already have 27,720 nice lists, and the count grows exponentially with `N`. We need to multiply choices, not visit lists.

## Count each prime's run

To multiply, we need positions whose choices are really free. Start with the ones that have none.

Position 6 is divided by 2 and by 3. The picture below shows what each of its values leaves for those two positions.

<figure data-figure="forced"></figure>

Six values give six different pairs, so positions 2 and 3 decide position 6. The same holds for any position with two or more different primes in it: 12 is decided by 4 and 3. This fact is called the Chinese Remainder Theorem.

That leaves the powers of primes. The powers of 2 are 2, 4, 8 and so on. They limit each other, but 4 and 3 share no divisor except 1, so neither limits the other. Each prime has its own run of positions, and the choices in different runs multiply.

### Read the fixed entries first

A fixed entry still matters at position 6. If it holds 4, then position 2 must hold 0 and position 3 must hold 1. So pass each fixed entry down to every power of a prime that divides its position.

<figure data-figure="fixed-entries"></figure>

Two entries may ask one position for different values. Then no list works, and the answer is 0. A fixed entry as large as its own position breaks the rules too.

### Count one run

Now take one prime at a time. In the run of 2, a value at position 4 is allowed when its remainder by 2 is allowed at position 2. Remainders repeat, so the row for position 4 is the row for position 2 written again and again. If a position has a forced value, every other value in its row becomes 0.

Watch the row above get copied, and watch what a forced value removes.

<figure data-figure="runs"></figure>

The last row of a run is its count. Each allowed value there fixes every smaller power, so it stands for one way to fill the run. The picture ends with 2 × 1 × 5 × 7 = 70.

### Why it's correct

Every nice list gives one allowed value at the top of each run. In the other direction, pick one allowed value at the top of each run. Those picks fix all the powers below them, and the powers fix every other position. So picks and nice lists match one to one.

The near miss is to skip fixed entries at positions like 6, since those have no choice of their own. On `[0, 1, -1, -1, -1, 0]` that returns 30. Position 2 holds 1, but position 6 asks it for 0, so the answer is 0.

### Cost

There are about `N / log N` primes up to `N`. Each fixed entry is checked against the primes up to its position, and each prime's rows hold fewer than `2N` values in total. Both parts take O(N² / log N) time. The rows and the forced values take O(N) space.
