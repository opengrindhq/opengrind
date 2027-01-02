## Pattern

Keep a running count per name in a hash map, and lower it each time a unit is used.

## Key insight

A request depends on one number: the units of its item left right now. Store the counts by name and each request is one lookup, plus one subtraction when it succeeds.

## Questions that lead there

1. Show `question`. Which requests get a unit, and why does the last one fail?
2. Two requests name the same item. Why can their answers differ?
3. How would you answer one request using only the two lists? Show `scan`, then step through it.
4. Look at the filled grid. Which of those reads did a request really need?
5. How many reads could that be for 100,000 items and 100,000 requests?
6. What would you like to hand over, and get back, to avoid the scan?
7. Show `lookup`, then step through it. What is stored after a request succeeds?
8. What should a name that isn't in the stock count as?
9. Show `never-lowered`, then step through it. Which step was forgotten?

## Traps

- **Never lowering the count.** Ask: "One unit, two requests for it. What does the second one see?" Let them run `repeat-trap`.
- **Checking only that the name is there.** Ask: "The name is in the list. Does that mean a unit is left?" Let them run `zero-stock`.
- **Reading a missing name as if it were there.** In Python, `stock[name]` raises an error for it. Ask what count it should have, then let them run `missing-item`.
- **Answering all requests for an item together.** Three requests for two units don't all fail. Ask which ones still succeed, then let them run `single-ink`.

## Prerequisites

- Lists and a single pass over them.
- Reading and writing a value by key in a dictionary or map.
