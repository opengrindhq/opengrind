## Pattern

Greedy with a max-heap: drive by, remember what you passed, and pay for the best of it only when you are stuck.

## Key insight

The car needs a stop only when it can't get to the next place. Every station it has passed costs the same one stop, so the biggest of them gets it furthest. The fuel counts from when it is needed, though the car took it as it drove by.

## Questions that lead there

1. Show `question`. How far does the starting fuel get the car? Which stations is that far enough for?
2. With no cleverness at all, how would you find the fewest stops? Show `every-set`, then step through it.
3. How do you know whether one set of stops works? What single number do you need?
4. Two plans both make one stop. One gets to mile 30 and the other to mile 45. Is the first ever worth keeping?
5. So what could you store for each number of stops? Show `furthest`, then step through it.
6. The car is short of the next station. Which stations could it have used by now? Show `which-station` up to the three choices.
7. Which one would you use, and does it matter how far back it stands? Now show the best choice.
8. When the car reaches a station, do you have to decide about it then?
9. What must you be able to find quickly each time the car is stuck? Show `when-stuck`, then step through it.
10. What goes wrong if it uses the oldest station passed? Show `oldest`, then step through it.
11. What if the car is stuck and no passed fuel is left?

## Traps

- **Using the oldest station passed.** Ask: "Which of the stations behind you gets the car furthest?" Let them run `oldest-first-trap`.
- **Treating an empty tank as stuck.** Ask whether a car that arrives with nothing left has arrived. Let them run `empty-tank-arrival`.
- **Walking the counts from low to high.** In the table of counts, one station is then used twice. Ask what happens to `reach[2]` right after `reach[1]` has taken this station's fuel.
- **Forgetting the target.** The car can clear every station and still be short at the end. Let them run `example-2`.

## Prerequisites

- A max-heap, or any structure that gives the biggest item quickly.
- A running total updated along a list.
- Saying why a greedy step is safe, at least informally.
