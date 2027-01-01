## Build every order

Each room waits for just one other room. But many rooms can be ready at the same time, and every choice leads to different orders.

The simplest way is to be the ant. Keep the rooms built so far. Pick a ready room, build it, and carry on. When all rooms are built, count one order. Then take the last room back and try the next ready one.

The picture below does this on the fourth example. Watch which turn is taken back at each step.

<figure data-figure="every-order"></figure>

It is correct, because every ready room is tried at every turn. But it finds the orders one at a time. When every room is joined to room 0, there are `(n - 1)!` of them. Each of the `n` turns also scans the rooms for ready ones, which comes to O(n!) time in that case. The space is O(n). We need to count orders without building them.

## Divide the factorial by each room's subtree size

Forget the rule for a moment. Then `n` rooms can be lined up in `n!` ways. Now ask how many of those line-ups obey the rule.

Take one room and everything below it. This group is the room's subtree, and the number of rooms in it is the subtree size. The room must come before all the others in its group. Say the group has 3 rooms. Each of them is first equally often, so the right one is first in one line-up of every 3.

The picture below shows this for room 3, whose group is rooms 3, 1 and 4. Watch the rows: the place of room 2 changes nothing.

<figure data-figure="one-in-three"></figure>

So a room with subtree size `k` keeps one line-up in every `k`. Dividing by every room's size in turn leaves the answer:

`n! ÷ (product of all subtree sizes)`

### Find the sizes

Walk the colony from room 0, level by level. This is a breadth-first search, and it meets each room after the room above it. Then go through that order backwards. Each room's size is complete by its turn, so one addition passes it up.

<figure data-figure="add-sizes"></figure>

### Multiply, then divide

Now multiply the sizes. The picture below says what share of the line-ups each room keeps, and ends with the answer.

<figure data-figure="divide"></figure>

The real numbers are huge, so the code keeps only remainders modulo `10^9 + 7`. Two remainders can't be divided directly. But the modulus is prime, and no size is a multiple of it. So multiply by the modular inverse instead, which is `product^(MOD - 2)`. It undoes a multiplication by `product`.

### Why the shares multiply

The rule for an upper room only says that it comes before its whole group. It says nothing about how the rooms below it line up among themselves. So the next room down is still first of its own group in one line-up of every `k`. Two groups side by side share no rooms, so they don't affect each other either.

### The trap

A room must come before every room below it, not only those joined to it directly. The picture below counts only the direct ones, on four rooms in a line.

<figure data-figure="children-only"></figure>

The order of the additions matters too. Room numbers say nothing about who is above whom. Adding sizes from the biggest number to the smallest fails on `prev_room = [-1, 2, 0]`, where room 1 hangs from room 2.

### Cost

The walk, the additions and the product each visit every room once. Raising to `MOD - 2` takes about 30 squarings, whatever `n` is. So the time is O(n). The child lists, the order and the sizes take O(n) space. Nothing recurses, so a line of 100,000 rooms is safe.
