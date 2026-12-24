## Pattern

Recursion that splits a job around one fixed step: a smaller copy of the job, the step, then another smaller copy. The rods change roles at each level.

## Key insight

The largest disk can move only when every smaller disk is on the spare rod. So clear the smaller disks onto the spare rod, move the largest, and put the smaller ones back on it. Clearing and putting back are the same job with one disk fewer.

## Questions that lead there

1. Show `question`. With one disk, how many moves do you need?
2. With two disks, which one has to move first? Where would you put it?
3. What if it goes straight to the rod where both must end? Show `straight-there`, then step through it.
4. The large disk uses two rods: the one it leaves and the one it lands on. So where must the small one wait?
5. Now take three disks. Where must disks 1 and 2 be when disk 3 moves?
6. Getting disks 1 and 2 there takes several moves. What job does that remind you of?
7. Once disk 3 has moved, what is left to do? Which rod is the spare one now? Show `clear-and-return`, then step through it.
8. When is a job so small that it needs no moves?
9. The plan does the smaller job twice and adds one move. So how many moves do four disks take?

## Traps

- **Sending the smaller disks straight to the target.** Ask: "Where must the largest disk land, and what is sitting there?" Let them run `two-disks`.
- **Mixing up the rods on the way back.** The smaller disks now start on the spare rod, and must land on the largest. Ask where they are and where they must go. Let them run `five-disks`.
- **Never changing the roles of the rods.** Passing the same three rods, in the same order, to every smaller job sends it from the wrong place. Let them run `example-1`.

## Prerequisites

- Writing a function that calls itself on a smaller input.
- Following a stack: only the top item can be taken.
