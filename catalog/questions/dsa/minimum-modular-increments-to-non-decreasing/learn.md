## Pattern

Binary search on the answer: name a limit on the bumps, check whether it works with one greedy scan, and rule out every limit on one side of it.

## Key insight

One operation can bump many values, so the operations needed are the most bumps any one value takes. For a fixed limit, let each value land as low as it can without going below the one before it. That leaves the most room for the rest. A limit that works makes every larger one work, so one check settles a whole side.

## Questions that lead there

1. Show `question`. With a modulus of 8, what does a 7 become after one bump?
2. How many operations does this list need? Show `shared-bumps`, then step through it.
3. One value needs 2 bumps and another needs 1. Why isn't that 3 operations?
4. Suppose no value may take more than 3 bumps. Which numbers can 7 become?
5. The value before it landed on 1. Which of those numbers keep the order, and which one would you pick?
6. Why is the lowest one never a mistake? Show `scan-limit`, then step through it.
7. Under limit 1, the 7 stays and the 0 has nowhere to land. Could an earlier choice have saved it?
8. Limit 1 is too small. Which other limits do you now know about? What if limit 3 works?
9. What is the largest limit you would ever need, and why?
10. Which limit should you check first? Show `halve-limits`, then step through it.
11. When `mid` works, why does `high` move onto `mid` and not past it?

## Traps

- **Forgetting that a value can come down.** Ask: "Can a value above the floor ever reach it?" Let them run `wrap-needed`, where leaving the 4 alone gives 3.
- **Adding up the bumps.** Ask: "Can two values share an operation?" Let them run `example-4`, where the sum is 3 and the answer is 2.
- **Keeping the old floor.** Ask: "Where does the floor start when you check a new limit?" Let them run `example-4`, where not going back to 0 gives 3.
- **Moving high past the middle.** Ask: "If this limit works, could it be the answer?" Let them run `small-drop`, where dropping the middle gives 0.
- **A negative remainder.** In C++, Java and JavaScript, ask what the remainder of a negative number is. Let them run `wrap-needed`, where it gives 0.

## Prerequisites

- The remainder operator, and counting that wraps back to 0.
- Binary search on a sorted list.
- Greedy choices, and saying why taking the lowest is safe.
