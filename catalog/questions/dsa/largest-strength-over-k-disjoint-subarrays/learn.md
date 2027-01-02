## Pattern

Dynamic programming along an array: for each count of subarrays, keep the best total with the last one still open, and the best with all of them finished.

## Key insight

The next element adds the same amount to every open total for the same subarray, wherever it started. A start that is behind stays behind, so one open total for each count is enough.

## Questions that lead there

1. Show `question`. Where do the three weights come from, and which sum would you like to be negative?
2. What can happen to one element? It extends a subarray, begins one, or is left out. What must you know to tell what it is worth?
3. Suppose the last subarray ends at the newest element. What do you need from everything before its start?
4. Show `every-start`, then step through it. Why does a cell hold −∞ when there are too few numbers? When does a cell copy the one to its left?
5. How many additions is that for 10,000 numbers and k of 99?
6. Show `one-start`, then step through it. The next number adds the same to both starts. Can the one behind ever catch up?
7. So how many open totals does each count need? What else must you keep, for when the next subarray begins?
8. Show `open-finished`, then step through it. At each step, which was larger: extending or beginning new? Was the number worth using at all?
9. With one array for each kind of total, why must the counts go from k down to 1?
10. Which box is the answer, and why not the largest finished box?

## Traps

- **Taking the best over any count.** The weights were set for exactly k. Ask: "How many subarrays did that total use?" Let them run `trap-fewer-looks-better`.
- **Starting impossible totals at 0.** A count that can't be reached then looks free. Ask: "With one negative number, can you choose nothing?" Let them run `min-size-negative`.
- **Forcing a gap between subarrays.** They may touch. Let them run `example-4`.
- **Going from the lowest count up.** One number then ends a subarray and begins the next. Let them run `example-1`.
- **Returning the open total.** The last number may be better left out. Let them run `example-2`.

## Prerequisites

- Arrays and a single pass over them.
- Maximum Subarray, where each element extends the run or begins a new one.
- Filling a table from smaller answers to bigger ones.
