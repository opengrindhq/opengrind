## Priority queue on the number of turns

Each dial's shortest turn is easy to find, but a dead end may sit on the way. Then the lock needs a longer route, and nothing in the target says which.

So look at what one move does. From any code, four dials can each turn up or down, which gives eight codes. The picture below tries all eight from `0000`.

<figure data-figure="one-turn"></figure>

Now each code is a point, and each turn is a step between two points. We want the shortest path from `0000` to the target that avoids the dead ends.

Following one route until it reaches the target is not enough, because another route may be shorter. Trying every route takes far too long. Instead, keep one number for each code: the fewest turns found so far.

Always take the waiting code with the fewest turns. More turns never make a route shorter, so no other waiting code can lead to a cheaper way in. Its number is final. A heap, or priority queue, hands over the smallest item each time.

The picture below runs this on a lock that dead ends have shut in. Watch the numbers spread out from `0000`.

<figure data-figure="cheapest"></figure>

Adding up each dial's shortest turn gives 2 here, because the last dial is only two turns away. But `0001` and `0009` are both dead ends, so the real answer is 4.

### Cost

There are S = 10,000 codes, and each one is worked through at most once. The heap costs about log S steps each time a code goes in or out. With D dead ends to load, that is O(S log S + D) time and O(S + D) space.

## Search outward from 0000, one turn at a time

The heap works to keep codes in order. Do we need it?

Every turn costs exactly one. So a new code always has one turn more than the code just taken, and nothing waiting has more than that. The new code belongs at the back. A plain queue, where codes join at the back and leave from the front, is already in order.

The picture below runs the same lock with a queue. Watch the counts along the line: they never go down.

<figure data-figure="outward"></figure>

This is breadth-first search. It finishes every code one turn away, then every code two turns away, and so on.

### Why the first arrival is the shortest

Codes are taken in order of turns. So whichever code reaches `0021` first gives it a route at least as short as any later one. That is why each code joins once, and why we can stop when the target is taken.

If the queue runs out first, every code the lock can show has been tried. The target was not among them, so the answer is -1.

### Traps

- **The start can be a dead end.** With `deadends = ["0000"]` the lock is jammed before the first move. Return -1 before searching.
- **Wrap the dials.** The target `9999` is 4 moves away, one down on each dial. Without the wrap it looks like 36. Turning down is the same as adding 9 and keeping the last digit, so `(digit + 9) % 10` handles it.
- **Mark a code when it joins the queue,** not when it is taken. Otherwise several codes can add it while it waits.

### Cost

Each of the S = 10,000 codes joins at most once and tries eight turns, so at most 80,000 turns are tried. Loading the D dead ends into a set takes D steps, and each lookup takes constant time. That is O(S + D) time. The set, the counts and the queue take O(S + D) space.
