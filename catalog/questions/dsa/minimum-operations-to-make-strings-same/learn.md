## Pattern

Breadth-first search over strings: each string is a point, each move is a line of cost one, and the search takes the nearest strings first.

## Key insight

Every move costs exactly one. So if all strings one move away are taken before any two moves away, and so on, the target is taken at its fewest moves. A string of 12 characters has few enough arrangements to remember them all.

## Questions that lead there

1. Show `question`. Where can the slot go from here, and what does each move leave behind?
2. Show `moves`, then step through it. Why is the last jump not allowed? Which kind of move changes the order of the letters?
3. How would you find any way to the target, with no cleverness at all?
4. Show `long-way`, then step through it. It found the target. Is its answer the one we were asked for?
5. Each string is a point and each move is a line. What is the question asking for now?
6. Which strings should be looked at first, so that the first arrival is the shortest? Where should a new string wait?
7. Show `nearest`, then step through it. Where do the new strings go at each step, and why there?
8. When the target is taken, could a shorter way still turn up?
9. What never changes, whatever moves you make? So when is the answer -1?
10. How many different strings are there at length 12, and how much work does each one take?

## Traps

- **Letting every jump through.** Ask: "Which two letters does a jump have to compare?" Let them run `jump-blocked-trap`: without the rule it gives 1, not 2.
- **Returning the first way found by going deep.** Ask: "Does the first way have to be the shortest?" Trying the left jump first, then the left slide, the right slide and the right jump, it gives 4 on `example-1`, not 2.
- **Counting only how far the slot has to travel.** On `example-2` the slot starts and ends in the same place, but the letters must swap. The answer is 3, not 0.
- **Forgetting the strings already reached.** Every move can be undone. Without a memory, and without comparing the letter counts first, `example-3` never ends.

## Prerequisites

- Graphs as points and lines, and a queue.
- A hash map from a string to a number.
- Swapping two characters of a string to make a new one.
