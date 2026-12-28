## Pattern

One pass from left to right that remembers only the last item still standing. It is a monotonic stack cut down to its top and its height.

## Key insight

Only the last survivor can eat the next fish, because every fish between them is gone. Survivors never get smaller from left to right, so if the last one can't eat the next fish, no earlier one can.

## Questions that lead there

1. Show `question`. Fish 0 is size 5 and fish 1 is size 3. What happens, and which fish does fish 0 face then?
2. Fish 2 is bigger than fish 1. Does that save it?
3. Someone compares each fish with the one that stood before it at the start. Show `start-neighbour`, then step through it. Where does it go wrong?
4. You could act out every meal and scan the row again each time. How much work is that for 100,000 fish?
5. Walk from left to right. When you reach a new fish, which fish still alive is facing it?
6. What do you need to know about that fish? Show `face-the-survivor`, then step through it.
7. Fish 3 rises above the shading. Could an earlier survivor still eat it? Why not?
8. Fish 5 is level with the shading. What happens?
9. Look at the green fish from left to right. What do you notice about their sizes?
10. What must the count be before the walk starts, and why?

## Traps

- **Comparing with the neighbour from the start.** Ask: "Is that fish still there?" Let them run `raw-neighbour-trap`.
- **Letting equal fish eat.** Ask what "strictly bigger" says about two fish of the same size. Let them run `two-fish-equal`.
- **Letting a bigger fish eat to its left.** Ask which way every fish faces. Let them run `two-fish-rising`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a value up to date while you scan.
