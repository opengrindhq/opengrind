## Pattern

Simulation with a queue: the waiting processes stand in a line, and the clock jumps from one slice to the next.

## Key insight

The order processes join the wait is the order they get the CPU, so a line replaces every search. All that is left to get right is who joins first when a slice ends: the new arrivals, then the process that just ran.

## Questions that lead there

1. Show `question`. Only process 1 is there at 0. How long does its first slice last, and what time is it then?
2. Processes 2 and 3 have arrived by then. Who gets the CPU next, and how do the rules tell you?
3. How would you pick the next process with no cleverness at all? How many processes does that look at for every slice?
4. If you kept the waiting processes in the order they began to wait, where would you take one from? Where would you put one?
5. A slice has just ended. Some processes have arrived, and the one that ran still needs time. Who joins the line first? Show `slices`, then step through it.
6. How long is a slice when a process needs less than the quantum?
7. The arrivals are not given in order. How can you let processes in without searching for them each time?
8. Nobody is waiting, but more processes will come. What should the clock do? Show `idle-jump`, then step through it.
9. What if the process that ran joined the line before the new arrivals? Show `wrong-tie`, then step through it.
10. How many slices can there be at most, and what does each one cost?

## Traps

- **Going back in line before the new arrivals.** Ask: "A process arrives at the moment the slice ends. Who waits in front?" Let them run `requeue-first-trap`.
- **Stopping when the line is empty.** The loop must go on while any process is still to arrive. Let them run `idle-gap`.
- **Taking the arrivals in the order given.** Process 1 may arrive after process 2. Let them run `unsorted-arrivals`.
- **Always moving the clock by a full quantum.** The last slice of a process may be shorter. Ask when a process that needs 1 unit finishes. Let them run `falling-bursts`.

## Prerequisites

- A queue: add at the back, take from the front.
- Sorting positions by a value, with a rule for ties.
- A loop that carries a clock.
