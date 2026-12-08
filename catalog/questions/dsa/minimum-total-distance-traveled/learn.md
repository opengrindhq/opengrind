## Pattern

Sort both lines of positions, then cut the robots into blocks, one block per factory. Use a table over how many robots are repaired so far.

## Key insight

Once the robots and factories are in order, a factory that repairs several robots can take neighbours only. Skipping over a robot that stands between two of its own never helps.

## Questions that lead there

1. Put the robots and the factories in order along the road. Which robot and which factory meet first?
2. If one factory repairs three robots, which three would make the shortest walk for it?
3. Can a factory with room for two ever be better off taking two robots that are far apart?
4. How many robots can one factory take at most? How does that limit the choices?
5. Suppose you know the cheapest way to repair the first few robots using the first few factories. What does one more factory add to that?

## Traps

- **Nearest factory first.** Ask: "What does the first robot take away from the second?" Let them run `trap-nearest-first`.
- **Ignoring the room.** Ask: "How many robots can the factory at 1 actually repair?" Let them run `trap-ignore-limits`.
- **Only one of the lists sorted.** Ask which robot is next to which factory after you sort only the robots. Let them run `unsorted-input`. If only the robots are sorted and the factories are left in the order given, `unsorted-factories` fails.

## Prerequisites

- Sorting a list of pairs by one field.
- Filling a table one row at a time, where each row uses the row before it.
- Seeing that a greedy choice can use up room that a later choice needed.
