## Pattern

A simulation that looks slow, rebuilt as a count: visit the values in sorted order and count how many elements still remain between the front and each one.

## Key insight

Each value leaves at its turn, and values leave in sorted order. The front only pays for elements still in the array; spots already emptied are skipped. So the moves before removing a value are the remaining elements between the front and its spot, counting around the end when the spot is behind the front. Keep a running count of what remains, so each value's moves come out quickly.

## Questions that lead there

1. Play the rules on the array 2, 1, 3 by hand. Which value leaves first, and what has to happen before it?
2. How many moves does the plain simulation make for 100,000 values in the worst order? Can you count them one at a time?
3. When the front passes a spot whose element is already gone, does that cost a move?
4. For the next value to leave, which elements does the front actually have to pass?
5. If you knew which positions still hold an element, how would you count the ones strictly between the front and the next value?
6. The next value may sit behind the front. How would the count change, and how could the count stay up to date as elements leave?

## Traps

- **Counting removed spots.** The candidate adds every position the front passes, even emptied ones. Ask whether an emptied spot can cost a move. Let them run `skip-removed`.
- **Forgetting the wrap.** The next value is behind the front, and the candidate counts a backwards stretch. Ask where the front has to travel to reach that value. Let them run `value-limit-mix`.
- **A total that is too small.** The answer grows past 2 billion for large arrays, so a 32-bit total wraps around. Ask how big the total can get for 100000 values. Let them run `descending-large`.

## Prerequisites

- Simulating a queue with rotations and removals.
- Running counts over positions, and how they change when an item is removed.
- Sorting indices by the value they hold.
