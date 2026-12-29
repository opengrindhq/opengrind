## Search the states level by level

A move that puts one letter right may put another wrong. So the strings don't tell us which move is best. We have to look at where the moves lead.

Start with one string and list what it can become. The picture below tries all four moves from `ab_aa`.

<figure data-figure="moves"></figure>

A slide never changes the order of the letters. Only a jump does: it swaps two neighbouring letters that differ. The jump on the right is blocked because its two letters are the same.

### Follow one line of moves

The simplest search makes a move, goes on from the new string at once, and never returns to a string it has seen. It stops when the target appears. This is depth-first search. The picture below runs it on the first example, `ab_` to `_ab`.

<figure data-figure="long-way"></figure>

It finds a way in 4 moves, but 2 are enough. Nothing makes the first way found the shortest.

### Take the nearest strings first

Look at the ring again. Each string is a point, and each move is a line between two points. The question is now a shortest path: how few lines join the start to the target?

Every move costs exactly one. So take all strings one move away, then all strings two moves away, and so on. A queue keeps that order. It is a line where strings join at the back and leave from the front.

This is breadth-first search. In the picture below, watch it spread both ways round the ring.

<figure data-figure="nearest"></figure>

A hash map holds every string reached and its number of moves. One lookup answers both "seen before?" and "how far?".

### Why the answer is the fewest

A string taken at 1 move adds strings at 2, and they wait behind every string at 1. So strings leave the queue in order of moves. When the target is taken, every nearer string has already been taken, and none was the target.

A string reached a second time can be skipped. The second way there takes at least as many moves as the first.

### When it can't be done

A move only shifts characters around, so the numbers of `a` and `b` never change. If the two strings hold different numbers, return `-1` at once, as on `example-3`.

If the numbers match, there is always a way. Jumps can swap any two neighbouring letters that differ, so every order of the letters can be reached. The check at the start therefore finds every `-1`. The `return -1` at the end is only there for safety.

### Traps

- **Check the jump rule.** Compare the letter passed over with the letter swapped. Without that check, `jump-blocked-trap` turns `_aa` into `aa_` in 1 move, and the answer is 2.
- **Remember the strings you reach.** Every move can be undone. Without the map, the search on `alternating-max` takes over 200,000 strings from the queue. With it, no more than 5,544 can ever join.

### Cost

For length n, the slot has n places and each of the other n - 1 characters is one of two letters. That is at most n × 2ⁿ⁻¹ strings. Each joins the queue once and tries four moves, and building a new string copies n characters. So the time is O(n² × 2ⁿ).

The map and the queue hold those strings, n characters each, so the space is O(n² × 2ⁿ) too. At length 12, that is at most 24,576 strings. One start reaches far fewer, because its numbers of `a` and `b` are fixed.
