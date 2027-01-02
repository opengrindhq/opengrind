## Pattern

Backtracking: place one number at a time, and take the last one back when the next has no place.

## Key insight

The two copies of k move as one pair, k + 1 spots apart, so each number needs only one choice. Placing the largest number first shows a bad choice early. Colouring the spots in turn shows which n can never work, with no search.

## Questions that lead there

1. Show `question`. How many numbers sit between the two copies of 3? Of 1?
2. How would you find an arrangement with no cleverness at all? How many orders is that for n = 3, and why is it hopeless for n = 20?
3. If the first copy of k is in spot `start`, where must the second go? So how many choices does one number need?
4. Which number has the fewest pairs of spots to choose from? Why place that one first?
5. Show `walk`, then step through it. Before each step, ask whether both spots of the pair are free.
6. Show `take-back`, and stop when only 1 is left. Which spots are free, and how far apart are they? Which number should move?
7. When 2 is taken back, which spots become free? Where does 2 go on testing from?
8. What must the search do before it can say that no arrangement exists? How long could that take?
9. Show `two-colours`. Which numbers put both copies on one colour? After the even numbers are placed, what is left for the odd ones?
10. Ask which n up to 8 can work, then show `which-n`. What does n leave after dividing by 4 when nothing works?
11. Show `too-close`. How many numbers sit between the copies? What should the code add to `start`?

## Traps

- **Copies k spots apart.** Ask how many numbers sit between the two copies of 1. Let them run `one-cell`.
- **Never taking a number back.** Ask what happens when the next number has no pair left. Let them run `seven`.
- **Freeing only one spot.** Ask what is left in the row after a number is taken back. Let them run `seven`.
- **Searching when no arrangement exists.** Ask how many choices must fail first. Let them run `thirteen`, which takes far too long without the check on the remainder.
- **Returning an empty list when nothing works.** Ask what the question wants back. Let them run `two`.

## Prerequisites

- Recursion, and how to put things back after a call returns false.
- Checking two spots of a list before writing to either.
- The remainder of a division, and odd and even numbers.
