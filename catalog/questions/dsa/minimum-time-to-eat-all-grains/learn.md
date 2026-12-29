## Pattern

Binary search on the answer: pick a time, test whether it is enough, and rule out every time on one side of it. The test is a greedy sweep from the left.

## Key insight

For a fixed time, the first hen that can reach the leftmost uneaten grain should take it, and then get as far right as it can. It can go left first or right first, and either order may win. More time never hurts, so one test settles a whole side.

## Questions that lead there

1. Show `question`. Who should eat the grain at 3? Who should eat the grain at 10?
2. Suppose I give you 5 seconds. How would you check whether that is enough?
3. Look at the leftmost grain nobody has eaten. Why start with that one?
4. With 2 seconds, can the hen at 0 help? What about the grains further right?
5. With 5 seconds, the hen at 7 must fetch the grain at 6. How far right can it also get? In which order did you walk?
6. With 4 seconds, it must fetch the grain at 5. Does the same order still win?
7. Show `one-time`, then step through it. At each step, ask which row gets further right, and why.
8. Why does getting as far right as possible never hurt the next hen?
9. 5 seconds is enough. What do you now know about 6? If 4 is too short, what about 3?
10. Which time is certainly enough? Think of one hen working alone.
11. Which time should you test first? Show `halve-times`, then step through it.
12. When `mid` is enough, why does `hi` move onto `mid` and not below it?

## Traps

- **Always going left first.** Ask: "The hen is at 10, with grains at 0 and 11. Must it go to 0 first?" Let them run `one-way-trap`, where that says 21 and the answer is 12.
- **Stopping at a hen that is too far to the left.** Ask: "This hen can't reach the grain. Does that mean nobody can?" Let them run `hens-scattered`, where stopping says 5 and the answer is 1.
- **Not sorting first.** Ask: "Is the first hen in the list the leftmost one?" Let them run `grains-falling`, where skipping both sorts goes wrong and the answer is 7.
- **A range that is too small.** Ask: "Is the distance between the outer grains always enough time?" Let them run `lone-hen-far-grain`, where that range holds only 0 and the answer is 5.

## Prerequisites

- Sorting a list, and walking two sorted lists together.
- Binary search on a sorted list.
