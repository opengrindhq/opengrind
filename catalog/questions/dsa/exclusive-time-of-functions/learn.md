## Pattern

Walk a timeline of events and keep track of which call owns each stretch of time. Calls nest, so the owner is always the most recent unfinished call.

## Key insight

Between two logs, exactly one function is running: the one that started most recently and has not ended. So each gap of time goes to that one function. An end log's tick belongs to the function that ends there, and the next free time begins after it.

## Questions that lead there

1. Between two consecutive logs, how many functions are running? Which one?
2. When a call starts, who owned the time just before it? Does that owner stop being charged?
3. When a call ends at time 5, does time 5 belong to it or to its caller?
4. Which structure gives you the most recent unfinished call quickly?
5. Do the calls below the top of the stack gain any time while the top one is running?

## Traps

- **Counting the child's time for the parent.** Ask: "While the child runs, is the parent on top?" Let them run `parent-and-child`.
- **One tick too early.** Ask: "The child ends at time 1. What is the first tick the parent owns again?" Let them run `child-then-parent`.
- **Ends are inclusive.** Ask: "How many time units are there from start 0 to end 0?" Let them run `single-at-zero`.

## Prerequisites

- Reading a log line and splitting it into parts.
- A stack, with push and pop.
