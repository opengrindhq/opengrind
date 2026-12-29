## Pattern

Build the plan from its last split backwards: join the two smallest, put the result back, repeat.

## Key insight

Two blocks under one split act like a single block that takes `split` plus the slower of the two. The two quickest blocks can best afford to wait, so they are paired first.

## Questions that lead there

1. Show `question`. With one worker and five blocks, how many splits does any plan need?
2. Show the first plan of `two-plans`. When is the 12 done, and which waits is it paying for?
3. All plans use the same number of splits. What could we change to end sooner? Now show the second plan.
4. Show the first half of `pair-as-one`. When are both blocks done? Does the quicker one matter?
5. So what single block could stand in for the pair? Show the other half.
6. Show the first plan of `trade`. Which two blocks wait for the most splits? What happens if they trade places with the two quickest?
7. Could that trade ever make a plan end later? Show the second plan, and check each block that moved. Then show the table under it.
8. After one pair is joined, what question is left? What do we need to find quickly, again and again?
9. Show `join-quickest`, then step through it. At the third step, ask where the 6 and the 9 came from.
10. What is the answer when there is only one block?

## Traps

- **Adding the split to the quicker half.** Neither half can start until the split is over. Ask: "Which of the two finished halves does the split have to wait for?" Let them run `two-blocks`: the mistake gives 9, not 12.
- **Forgetting the split.** Taking only the larger of the two gives the longest block's time. `two-blocks` catches this too.
- **Sorting once and joining left to right.** The joined piece may no longer be among the smallest. Let them run `eight-ones`: one growing piece gives 8, not 4.
- **Splitting evenly whatever the times.** Let them run `one-giant`: the long block waits for at least three splits, when one is enough.
- **Adding a split for a single block.** Ask what the loop does when the heap starts with one value. `single-block` catches it.

## Prerequisites

- A min-heap: take out the smallest value, or add one, in O(log n).
- Reading a tree from the bottom up.
- Saying why a greedy step is safe by trading two items in a plan.
