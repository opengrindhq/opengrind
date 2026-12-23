## Pattern

A simulation that looks slow, rebuilt as a count: visit the values in sorted order, and count how many numbers are still left between the front and each one.

## Key insight

The numbers can stay where they are while the front walks round them. Stepping past a number costs one move only if it is still there. So the moves before a removal are the numbers left between the front and the next smallest one.

## Questions that lead there

1. Show `question`. Which number leaves first, and what has to happen before it can?
2. Show `play-queue`, then step through it. Which numbers move in each step, and why may none of them be removed?
3. How many operations does that take for 100,000 numbers in descending order?
4. In what order do the numbers leave? Do you need the queue to know that?
5. What if the numbers stayed in their spots and only the front moved? Show `walk`, then step through it.
6. When the front steps over a crossed-out spot, does that cost a move?
7. The next number may be behind the front. Which two stretches does the front walk then?
8. If you knew how many numbers are left in the first `p` spots, for any `p`, how would you get the moves?
9. How could you keep those counts up to date without scanning every spot? Show `blocks`, then step through it. Which blocks add up to the first 3 spots?
10. Show `block-counts`, then step through it. Which blocks change when a number leaves?

## Traps

- **Counting empty spots.** Every spot the front passes gets counted, even an empty one. Ask whether stepping over an empty spot costs a move. Let them run `skip-removed`.
- **Forgetting the wrap.** The next number is behind the front, and the count comes out negative or too small. Ask which way the front has to walk. Let them run `value-limit-mix`.
- **A total that is too small.** With 100,000 numbers the answer passes 2 billion, so a 32-bit total overflows. Ask how big it can get. Let them run `descending-large`.

## Prerequisites

- A queue: taking from the front, adding at the back.
- Sorting positions by the value they hold.
- Prefix counts: the count in a stretch as one count minus another.
- Reading a small number in binary.
