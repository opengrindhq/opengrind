A queue hands values out in arrival order, and a stack hands out its newest value first. The job is to get the oldest value to the top when it is needed.

## Move everything on every read

Keep one stack with the newest value on top. When `pop` or `peek` is called, move every value onto a second stack. Moving them reverses the order, so the oldest value now sits on top. Read it, or pop it, and then move the rest back.

Every answer is right, but every read moves every value held. A long run of reads costs O(n) each, so O(n) time per operation and O(n) space.

## Inbox and outbox, move only when empty

Use two stacks. New values go onto the inbox. The outbox holds values ready to leave, with the oldest on top.

When `pop` or `peek` is called and the outbox is empty, move the whole inbox across. That reverses it, so the oldest value lands on top of the outbox. If the outbox still has values, leave both alone: its top is already the front of the queue.

Take pushes 4, 6, 1, then pop, push 3, peek, and pop. The inbox holds `4, 6, 1` with 1 on top. The first pop finds the outbox empty, so it moves the inbox across, giving outbox `1, 6, 4` with 4 on top. Pop returns 4. Push 3 goes to the inbox. Peek finds 6 on top of the outbox and returns it without moving anything. The last pop returns 6.

Each value crosses from the inbox to the outbox at most once, so n operations move at most n values. That is O(1) amortized time per operation and O(n) space.
