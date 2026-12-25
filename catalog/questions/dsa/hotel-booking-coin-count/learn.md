## Pattern

One pass over a list with one counter, where only one kind of item adds to it.

## Key insight

A coin comes in only when a room is booked. The list is valid, so every `+` query is a real booking. The answer is the number of `+` queries, and the rooms never have to be tracked.

## Questions that lead there

1. Show `question`. What does each kind of query do, and which kind pays?
2. How would you work out the coins by hand, keeping track of every room?
3. Show `rooms`, then step through it. Before each step, ask whether this query brings in a coin.
4. Stop when room 2A is booked a second time. Does it pay again? Why?
5. Show the last step. Which queries have a green cell in their row? Could a `+` ever have none?
6. So did we ever use the state of a room to decide on a coin? What is left to keep?
7. Show `signs`, then step through it. Which part of each query does the code read?
8. Show `wrong-counts` one row at a time. Before each total, ask what this way of counting gets wrong.

## Traps

- **Counting every query.** Ask whether freeing a room pays anything. Let them run `nine-z-again`.
- **Counting different rooms.** Ask what happens when a room is booked a second time. Let them run `same-room-cycles`.
- **Taking a coin back on every free.** Ask whether the rules ever take a coin away. Let them run `one-floor-toggles`, where this gives 0 and the answer is 3.

## Prerequisites

- Walking a list of strings and reading the first character of each.
- Keeping a counter while you go through a list.
