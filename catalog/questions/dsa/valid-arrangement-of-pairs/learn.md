## Pattern

A walk on a directed graph that uses every edge exactly once (an Eulerian path). First count to find the start. Then write the answer from its last number, with a stack.

## Key insight

The first time the walk gets stuck, it is at the end of the line, because every other number has an arrow out for each arrow in. So write that number last and step back. An arrow left unused on the way starts a loop that comes back and fits in right there.

## Questions that lead there

1. Show `question`. What has to match between two neighbouring pairs?
2. How would you find a valid line with no cleverness at all? Show `every-line`, then step through it.
3. Which first pairs could never have worked? What is different about the number 2?
4. Think of a number in the middle of a line. How do its arrows in compare with its arrows out?
5. So how can you find the start before walking? Show `find-start`, then step through it.
6. What do the counts look like when the line ends where it began? Where can you start then?
7. Walk from 2 and take the arrow to 9 first. You are stuck. What does that tell you about 9? Show `from-the-end`, then step through it until 9 is written.
8. The number 2 still has an unused arrow. Does it go before or after the part already written?
9. Where does that loop have to end? Step on until 2 is written.
10. The code adds each finished number to the end of a list. What must it do before returning?

## Traps

- **Starting from the first pair.** Ask: "Which number has one more arrow leaving than arriving?" Let them run `start-in-middle`.
- **Stopping at the first dead end.** Ask: "What happens to the pairs you have not used?" Let them run `dead-end-trap`.
- **Forgetting to reverse.** Ask which number was written down first. Let them run `two-pairs`.
- **Adding a loop at the end of the line.** Writing numbers down as they are reached puts the loop after the dead end. Ask where the loop began. Let them run `spliced-tail`.

## Prerequisites

- Directed graphs as lists of edges, and the lists of arrows leaving each number.
- A stack, and the idea of a depth-first walk.
