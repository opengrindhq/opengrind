## Pattern

A sliding window with counts. It grows on the right until it holds every extra copy, then shrinks on the left for as long as it still does.

## Key insight

Letters outside the stretch don't change, so the stretch must hold every copy above a quarter of the string. Holding those is also enough, because the letters that fall short fill the stretch exactly. The question becomes: which is the shortest stretch that holds every extra?

## Questions that lead there

1. Show `question`. How many times should each letter appear once the string is balanced?
2. Pick any stretch. Which letters can you change, and which are stuck?
3. Q appears four times and its share is two. What does that say about the stretch? Show `extras`, then step through it.
4. E never appears. Does the stretch have to hold anything because of that?
5. Suppose a stretch holds every extra. Can you always finish the job, whatever else is in it? Show `refill`, one stage at a time.
6. How would you find the shortest such stretch with no cleverness at all? How many stretches is that for 100,000 letters?
7. A stretch holds every extra. What could you try next without counting again from nothing?
8. Show `window`, then step through it. Why does it drop letters twice in a row near the end, and why does it stop?
9. Show `settled`, then step through it. When the window lacks a copy, what do you know about every stretch inside it?
10. Once a start has worked, can a later end give it a shorter stretch? So does `left` ever move back?
11. What would this search report on a string that is already balanced?

## Traps

- **Presence instead of counts.** Ask: "Two Qs are extra. Is one Q in the window enough?" Let them run `example-4`: looking for one of each returns 2, not 4.
- **Returning the number of extras.** Ask: "Do the extras always stand next to each other?" Let them run `example-4`: three are extra, but the answer is 4.
- **Shrinking one step only.** Ask: "One letter was dropped and the window still works. What now?" Let them run `example-4`: a single drop each time returns 5.
- **Skipping the balanced check.** Ask: "When nothing is extra, which windows hold everything?" Let them run `already-balanced`: the search reports 1, not 0.
- **Asking for letters that fall short.** Ask: "Must the window hold an R when R is under its share?" Let them run `example-1`: it returns 8, not 2.

## Prerequisites

- Counting letters with a map or an array.
- Two positions that only move forward along a string.
- Adding up the work of a whole pass, not one step.
