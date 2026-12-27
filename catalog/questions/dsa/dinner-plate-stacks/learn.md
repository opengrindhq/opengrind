## Pattern

Two heaps of stack numbers with lazy deletion: leave an old number where it is, and drop it when it reaches the front.

## Key insight

A push needs only the leftmost stack with room, and a pop only the rightmost stack with plates. Keep one heap for each. List a stack again whenever it gains room or a plate, and check the front stack before using it.

## Questions that lead there

1. Show `question`. After the first five pushes, which plates are on which stack?
2. What must be true of the stack a push uses? And of the one a pop uses?
3. What is the simplest way to find each one? Show `scan`, then step through it.
4. With capacity 1 and 200,000 pushes, how many counts does that read?
5. What goes wrong if a pop always looks at the last stack? Show `last-only`, then step through it.
6. So which stacks must a push remember, and which one should be ready first?
7. A stack was listed because it had room, and then it filled up. When could that old number give a wrong answer?
8. How can you tell that the front number is out of date? Show `find-room`, then step through it. Why is it safe to drop a full stack?
9. What does a pop need to remember? Show `find-plates`, then step through it. Why does 2 come up twice?
10. When must a stack be listed again? Show `whole-test`, then step through it.
11. How many numbers can be dropped in all, over every call?

## Traps

- **Popping only from the last stack.** It can be empty while others hold plates. Let them run `emptied-last-stack`.
- **Forgetting to list a stack again after taking a plate.** The next push skips the space it left. Let them run `example-4`.
- **Trusting the front without checking it.** A listed stack may have filled up since, and it gets a plate too many. Let them run `example-1`.
- **Dropping only one old number.** Two or more can wait in front, one behind another. Let them run `ramp-up-then-drain`.
- **Removing an empty stack from the row.** Every stack to its right then changes its number. Let them run `example-2`.
- **Reading a stack that doesn't exist.** The index can be past the end of the row. Let them run `far-stack-index`.

## Prerequisites

- A stack: the last plate put on is the first one taken off.
- What a heap offers: the smallest or largest item in front, and O(log n) to add an item or remove the front one.
