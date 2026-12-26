## Sort both lists and pair them in order

What a student walks depends on which seat they take, and each seat goes to only one student. So the students can't choose one by one.

The simplest correct way is to try every way to hand out the seats. With 10 students there are already over 3 million ways, and `n` can be 100. We need a reason to skip almost all of them.

The tempting shortcut is to send everyone to their nearest seat. The picture below tries it on the fourth example. Watch the seat at 7.

<figure data-figure="nearest"></figure>

Two students claimed one seat, so somebody has to walk further. But who?

Look at two students whose walks cross. One starts below the other but ends above. Somewhere on the way they stand on the same spot, and there they can trade seats. The picture below shows what that saves.

<figure data-figure="trade"></figure>

Trading costs nothing, and walking straight to the new seat is never longer. So **two walks never need to cross**.

If no walks cross, the lowest student has the lowest seat, the second lowest has the second lowest, and so on. Sort both lists, and each student's seat is at the same position in the other list. The picture below walks the fourth example again.

<figure data-figure="in-order"></figure>

The student at 3 gives up the seat they are standing at. They step down to 2, so the student at 6 can stop at 3. Together that is 1 + 3 = 4 moves. Staying put would send the student at 6 all the way to 2, which is also 4 moves. Both walks go the same way there, so undoing the crossing saves nothing. It never costs anything either.

### Why it's correct

Take any best seating. If two walks cross, trade those two seats: the total doesn't go up. Keep going until the students and their seats are in the same order. That is the pairing we build, so its total is the best possible. Changing a best answer into ours without losing anything is called an **exchange argument**.

Students or seats that share a spot are no problem. Swapping two equal spots changes no distance.

### The traps

**Pairing in the order given.** The first student has nothing to do with the first seat. On `seats = [10, 1]` and `students = [2, 9]` it gives 16 moves, but the answer is 2.

**Sorting only one list.** On `seats = [1, 10]` and `students = [9, 2]`, the seats are in order already. The students must be sorted too, or the total is again 16 and not 2.

**Taking the nearest free seat.** This fixes the clash, but an early student can take a seat that a later one needs. It depends on who goes first.

### Cost

Sorting takes O(n log n) time, and adding up the walks takes O(n). So the total is O(n log n) time. The sorted copies take O(n) space, and they leave the caller's lists as they were.
