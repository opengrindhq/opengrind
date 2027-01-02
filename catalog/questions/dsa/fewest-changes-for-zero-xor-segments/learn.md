## Pattern

Dynamic programming over an XOR. The array splits into `k` columns, and the state is the XOR of the values chosen so far.

## Key insight

Numbers `k` apart must be equal, so each column ends up as one value, and those values must XOR to zero. How an XOR was made doesn't matter, only its cheapest cost.

## Questions that lead there

1. Show `question`. If you change one number in the middle, how many windows does it touch?
2. Show `slide` up to the two windows. Which number leaves, and which one comes in?
3. Both windows must have XOR zero. What does that say about those two numbers? Show the two that differ.
4. Now show the numbers folded into rows. What must be true of each whole column at the end?
5. Is it enough that every column holds one value? What else must hold?
6. What does it cost to keep a value that `c` of a column's numbers already hold?
7. And what does a value the column doesn't hold cost? Show `combinations`, then step through it.
8. Look at the two blue boxes at the end. Did it matter how we reached that XOR?
9. So what would you remember after each column? Show `boxes`, then step through it.
10. Why is the cheapest box enough when a column takes a new value?

## Traps

- **Making each column constant and forgetting the XOR.** Keeping the most common value everywhere returns 0 on `example-3`. Ask them to XOR the three values.
- **Trying only values a column already holds.** Let them run `needs-new-value`. Ask what the 4 would have to become.
- **Charging the whole column for a value it holds.** Let them run `example-2`, where nothing needs to change. Ask which numbers already match.
- **Too few boxes.** Stopping at the largest value loses the XORs above it. Let them run `mirror-windows`, whose largest value is 9. Ask what 8 XOR 3 is.

## Prerequisites

- XOR: a value XORed with itself is zero, and the order doesn't matter.
- Counting values with a hash map.
- Filling one row of answers from the row before it.
