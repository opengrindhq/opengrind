## Search every value

Doubling climbs fast, but it rarely lands on the number you want. Some subtracts are needed too, and where you put them changes the count.

The simplest way is to try every order of presses, shortest first. List all the numbers one press can show, then all the numbers two presses can show, and so on. Trying values in this order is called breadth-first search. The first time the target comes up, its count is the fewest.

The numbers need a ceiling, or the doubles never end. No shortest route goes past twice the larger of the two inputs.

The picture below runs it from 4 to 6. Watch the numbers fill in outward from 4. Even here, six numbers are reached to answer a two-press question.

<figure data-figure="spread"></figure>

It is correct, because a number is only taken after every number with fewer presses. But the target can be a billion, and most values below the ceiling may get visited. That is O(max(start, target)) time, and the same space for the counts.

## Work backwards from the target

Going forward, every number offers two presses, and both look possible. So ask the opposite question: what did the display show just before the target?

- **The target is odd.** A double is never odd. So the last press was a subtract, and the number before it was one higher.
- **The target is even.** It may have come from a double or from a subtract. Now there are two ways to undo, and we need to pick one.

The picture below tries both, from 10.

<figure data-figure="halve-first"></figure>

Adding first is wasteful. After one add the number is odd, so a second add must follow before it can be halved. Those two adds before the halving equal one add after it. So when a halving is still to come, halve right away.

And a halving is still to come whenever the target is above the start. Only a double makes the display larger, so the route has at least one.

Once the target is no bigger than the start, stop. Subtracts alone go straight down from the start, one press each, so add the gap.

The picture below undoes the presses for the first example. Watch the lower row fill in from the right: it is the route itself, in the order you press it.

<figure data-figure="walk-back"></figure>

At every step one undo is forced, or at least as good as any other. Picking the best move at each step and never going back is called a greedy algorithm.

### The traps

Move an odd target up, not down. From 3 to 7, stepping down to 6 undoes a press that doesn't exist, and gives 2 presses. The answer is 4.

Don't forget the gap. From 4 to 6, one halving lands on 3, below the start. The route still needs the subtract from 4 to 3, so the answer is 2, not 1.

### Cost

An odd target takes one add, and the next step halves it. So the target roughly halves at least every two steps. That is O(log target) time: a billion takes at most about 60 steps. The gap is one subtraction in the code, however large it is. Only a few numbers are kept, so space is O(1).
