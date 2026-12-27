## Pattern

Counting how many people are free at once: turn each stretch into a +1 and a −1, sort them by time, and sweep along the clock.

## Key insight

The number of people free changes only where a stretch starts or just after one ends. Join each person's overlapping stretches first, and nobody can add more than one. Then a count of K means K different people, so everyone is free at that moment.

## Questions that lead there

1. What is being asked? Show question. Which of the three is free at 5?
2. Pick one moment. How would you check whether it works?
3. There are up to a billion moments. Take one that works and slide it back in time. When does the first person drop out?
4. So which moments are worth checking? Show each-start, then step through it. Why does Cara count once at 3?
5. How much work is that for 100,000 stretches? What is being counted again and again?
6. As time moves on, when does the number of people free go up, and when does it go down?
7. What goes wrong if one person has two stretches that overlap? Show to-changes, then step through it.
8. Ana is free from 2 to 3. At which time should the count go down, and why not at 3?
9. Show walk, then step through it. What does a count of 3 prove here?
10. A −1 and a +1 fall at the same time. Which goes first? Find that step in walk.
11. Show counted-twice, then gone-too-soon. Let them say what each version got wrong before the last step.

## Traps

- **Not joining one person's stretches.** Ask: "Whose lines are open when the count says 2?" Let them run `double-count-trap`.
- **Putting the −1 on the end itself, and taking it first.** Ask: "Is the first person still free at 3?" Let them run `touch-at-one-point`.
- **Putting the −1 one moment later, but taking the +1 first at a shared time.** The first person was gone after 3, and the second arrives at 4. Let them run `just-apart`.
- **Joining before sorting.** With 9 to 10 first in the list, 1 to 2 starts before 10, so the join test takes it in and it is lost. Let them run `unsorted-stretches`.

## Prerequisites

- Sorting a list of pairs, by the first number and then the second.
- Merging overlapping intervals.
