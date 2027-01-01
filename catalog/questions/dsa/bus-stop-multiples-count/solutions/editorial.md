## Check every smaller stop

Every stop shows a mix of buses. Some start there, and some started at a smaller stop. We only want the first kind.

Where can the second kind come from? A bus from stop `j` stops only at multiples of `j`. So it reaches stop 6 only if `j` divides 6. Those are stops 1, 2 and 3, and stop 6 itself.

That gives a direct method. Go through the stops in order. For each one, check every smaller stop. If its number divides this one, add up the buses that start there. Take that sum away from the buses here, and the rest start here.

The picture below runs this on the first example. Each column is a stop, and each row holds the buses that started at one stop. Watch the blue cells: they are the smaller stops each step had to check.

<figure data-figure="by-column"></figure>

The sum must use the buses that **start** at the smaller stop, not all the buses there. Stop 4 has 6 buses. Stop 1 starts 2 of them and stop 2 starts 1, so 3 start at stop 4. Taking away all 3 buses at stop 2 would remove the ones from stop 1 twice.

It is correct, but it checks every pair of stops. For 100,000 stops that is almost 5 billion checks. Time is O(n²), which is too slow. Space is O(n) for the answer.

## Subtract from multiples

Most of those checks find nothing, because few smaller numbers divide a given stop. Finding who reaches a stop means searching. Finding where a stop's buses go needs no search: from stop 2 they go to 4, 6, 8 and so on.

So turn it around. Once we know how many buses start at a stop, take them away from each of its later multiples at once.

Start with a copy of `stops`, called `counts`. Go through it from stop 1 to stop `N`. Whatever is left at stop `i` starts there. Take that number away at `2i`, `3i` and so on, up to the end.

The picture below uses the same grid, now filled one row at a time. Watch the bottom row: a green number is final, and a blue one is where this step takes buses away.

<figure data-figure="by-row"></figure>

The first method made 15 checks on these six stops. This one makes 8 subtractions, one for each number above a stop's own green cell.

### Why each count is final

When we reach stop `i`, every smaller stop has had its turn. Each one that divides `i` has taken its buses away from stop `i`. No larger stop can send a bus back to `i`. So what is left started at `i`, and nothing changes it later.

### Two slips to avoid

Read the leftover in `counts`, not the number in `stops`. On the first example, using `stops` takes away too much, and stop 6 ends at -3 instead of 1.

Start at `2i`, not at `i`. Starting at `i` takes each stop's count away from itself, so every answer becomes 0.

### Cost

Stop 1 has about `n` multiples, stop 2 about `n/2`, stop 3 about `n/3`. The sum `n + n/2 + n/3 + ...` is the harmonic series times `n`, and it grows like `n log n`. So time is O(n log n). For 100,000 stops that is about a million subtractions.

Space is O(n) for the copy, which is also the answer. Walking over the multiples of each number in turn like this is called a sieve, as in the Sieve of Eratosthenes for finding primes.
