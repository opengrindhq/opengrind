## Pattern

A fixed sum plus one best change. Add up what every choice shares, then pick the single swap that costs least.

## Key insight

Every trip after the first is a round trip from the tower, whatever the order. So the total is all the round trips plus the extra for one person: their distance from the start, minus their distance from the tower.

## Questions that lead there

1. Show `question`. The rescuer is at the tower and goes to fetch one person. How long is that trip?
2. Does that length depend on whether the trip is second or last?
3. Which trip is different, and what is different about it?
4. So how many choices really matter? Show `try-each-first`, then step through it.
5. Look down one column of the finished rows. What changes, and what stays the same?
6. How much adding is that for 100,000 people?
7. Take the far person alone. Show `swap-one-walk`. Which part of the trip changes when they go first?
8. Write that change as a subtraction. When is it below zero?
9. What two numbers do you need to keep while you go through the list? Show `one-pass`, then step through it.
10. Before the last step, ask which person goes first, and what the answer is.

## Traps

- **Fetching the nearest person first.** Ask: "How far are they from the tower?" Someone farther from the start can save more. Let them run `example-4`: it gives 33, and the best is 31.
- **Fetching the first listed person first.** The list is in no special order. Let them run `first-listed-trap`.
- **Leaving out the start cell.** Counting only round trips is wrong whenever the smallest extra isn't zero. Let them run `example-2`.
- **Starting the smallest extra at zero.** Someone must go first, even if it costs more. Let them run `single-far-end`: it gives 8, and the answer is 13.

## Prerequisites

- The distance between two grid cells when you move one step at a time.
- Keeping a running sum and a running minimum in one pass.
