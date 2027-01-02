## Pattern

Count the stored values by their first bits. Then find the k-th largest by walking down from the top bit, with one count to check at each bit.

## Key insight

At the first bit where two numbers differ, the one with the 1 is larger. So every value in the 1 branch beats every value in the 0 branch, and their counts alone say which branch holds the k-th largest. The collection grows by one value a query, and storing it only adds one along a single path.

## Questions that lead there

1. Show `question`. Which value does the last query find, and what does it output?
2. What happens to that result before the next query runs?
3. How would you answer each query with no cleverness at all? What does sorting again every time cost for 100,000 queries?
4. Write 3, 5 and 8 in binary with four bits. Reading from the left, where can you tell that 8 is the largest?
5. One value has a 1 at the top bit, and you want the 2nd largest. Which values can you leave, and what does k become?
6. Now k is 1, and one of the values left has a 1 at the next bit. Which branch do you go to?
7. What would you need to keep, so that no value is read during the walk? Show `walk`, then step through it.
8. In `walk`, why does k change at the first bit and not at the second?
9. Show `queries`, then step through it. What does storing 3 a second time change?
10. What goes wrong if a result isn't stored? Show `not-stored`.
11. Why are 30 bits enough for every stored value?

## Traps

- **Leaving the results out of the collection.** Ask how many values are stored before query 3. Let them run `outputs-stored-trap`.
- **Going to the 1 branch only when it holds more than k.** Ask what happens when it holds exactly k. Let them run `example-1`.
- **Not taking the count off k.** Ask how many larger values the walk stepped past. Let them run `example-1`.
- **Skipping the modulo.** Ask how large an XOR of two inputs can get. Let them run `mod-applied`.

## Prerequisites

- Reading a number in binary, and reading one bit with a shift.
- What XOR gives.
- A tree where each node has up to two children.
