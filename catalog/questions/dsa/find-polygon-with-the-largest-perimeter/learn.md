## Pattern

Sort, then a greedy walk from the shortest side up, keeping a running sum of the sides before.

## Key insight

Once one side is the longest, every side that isn't longer should join it. Each one makes the others reach further and makes the perimeter larger. In sorted order those are all the sides before it, so one running sum tests each side with a single addition.

## Questions that lead there

1. Show `question`. When do some sides close into a polygon, and what happens when the others only match the longest?
2. How many choices of sides are there, and what does one more side do to that number?
3. Say 5 is the longest side. Which others should join it? Show `partners`, one step at a time.
4. Could leaving a side out ever help? What does it do to the reach, and to the perimeter?
5. What could you do to the list first, so that the sides to add are always easy to find?
6. Show `add-afresh`, then step through it. How many numbers does each row add that the row above added already?
7. The sum for one side is done. What is the least work that gives the sum for the next side?
8. Show `carry`, then step through it. Before each step, ask whether the side closes.
9. A side fails as the longest. Why do we still add it to the running sum?
10. Why is the last side that closes always the best one?
11. Why does the code never check that there are three sides?

## Traps

- **Only trying the three longest.** Ask: "Can a polygon have more than three sides?" Let them run `many-small-trap`.
- **Accepting a match.** Ask what shape 2, 3 and 5 make. Let them run `flat-trap`.
- **Giving up when the longest side fails.** Ask: "Does one giant side spoil the others?" Let them run `drop-the-giants`.
- **Stopping once a side fails.** Ask: "Could a longer side still close?" Let them run `invalid-in-the-middle`.
- **A 32-bit sum.** In C++ or Java, ask: "How large can the perimeter get?" Let them run `overflow-check`.

## Prerequisites

- Sorting a list of numbers.
- The polygon rule: the longest side is strictly shorter than the others added together.
- The largest value a 32-bit integer holds.
