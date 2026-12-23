## Pattern

Fast and slow pointers, on a list read as arrows. Each number names a position, so the list can be walked like a linked list that loops.

## Key insight

Equal numbers point to the same position, so the repeated value is the only position with two or more arrows into it. The walk from position 0 must go round a loop. The position where the loop starts has one arrow from outside and one from inside, so it is the repeated value.

## Questions that lead there

1. Show `question`. There are ten numbers and nine values. Why must some value repeat?
2. How would you find it if memory were free? What does the memory limit rule out?
3. Pick a middle value and count the numbers up to it. What does it mean if there are more numbers than values? And if there aren't? Show `halve-values`, then step through it.
4. What does that cost? Can we avoid reading the whole list again and again?
5. Every number is between 1 and n. What else in this list runs over those same numbers? Show `jumps` one part at a time.
6. In that picture, how do you spot the repeated value?
7. Start on 0 and follow the arrows. Why must you end up going round a loop, and why is 0 never on it?
8. Where does the loop start, and why must that position be the repeated value?
9. How can two walkers get onto the same position with no memory? Show `meet`, then step through it.
10. How many more jumps has fast made than slow when they meet? What do those extra jumps add up to?
11. Put slow back on 0. How far ahead is fast now? Show `entrance`, then step through it.

## Traps

- **Subtracting the sums.** Ask what the difference gives when a value appears three times. Let them run `triple-trap`.
- **Stopping at the first meeting.** Ask how many arrows lead into the position where they met. Let them run `meeting-trap`.
- **Looking only at neighbours.** Ask whether equal values have to sit next to each other. Let them run `repeat-first`.
- **Comparing before the first jump.** Both walkers begin on 0, so a check made before they move says they have met.

## Prerequisites

- Lists and positions that start at 0.
- Following links from one node to the next, as in a linked list.
- The pigeonhole principle: more items than slots means some slot holds two.
