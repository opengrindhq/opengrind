## Pattern

Sort, then two pointers from opposite ends, taking the stronger end each time.

## Key insight

In sorted order, the distance from the centre never shrinks as you move away from it. So the strongest value left is always at one of the two ends.

## Questions that lead there

1. Show `question`. Is the largest value always the strongest? What is strength measured from?
2. How would you find the centre? With eight values, which position is it?
3. Now you know the centre. How would you find the four strongest with no cleverness at all? Show `measure-all`, then step through it.
4. What shape do the columns make? Why do they fall, and why do they rise?
5. In the sorted list, where did the four green values sit?
6. So how many values do you have to measure to find the strongest one?
7. Take that value away. Is what is left still sorted? What does that let you do next?
8. Suppose the two ends are the same distance from the centre. Which one do you take, and which side is it on? Show `walk-in`, then step through it.
9. Which values did the walk never measure? Why is that safe?

## Traps

- **Taking the upper middle as the centre.** Ask which position is the centre of four values. Let them run `even-length-centre`: position two gives 1 and 4 instead of 4 and 3.
- **Giving a tie to the smaller value.** Ask what happens when both ends are equally far. Let them run `tie-takes-bigger`: the smaller value, 1, comes back instead of 9.
- **Reading the centre before sorting.** The middle of the list as given can be any value. Let them run `negatives-with-tie`.
- **Taking the largest values.** Ask whether a small value can be strong. Let them run `rising-evens`, where 2 and 4 belong in the answer.
- **Sorting numbers as text in JavaScript.** A plain sort there puts 10 before 2. Let them run `rising-evens`, and ask what the comparison function is for.

## Prerequisites

- Sorting a list, and reading a position in it.
- Absolute value as a distance.
- Moving two positions through one list.
