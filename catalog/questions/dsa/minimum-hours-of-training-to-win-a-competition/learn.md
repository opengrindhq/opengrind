## Pattern

A greedy pass for each stat: find the smallest start that survives every fight, then train only the gap.

## Key insight

Training energy never changes experience, and training experience never changes energy. So each stat has its own smallest start, and the hours are the two gaps added up.

## Questions that lead there

1. Show `question`. What do you need to beat the first opponent, and what do you have after that win?
2. How would you find the hours with no cleverness, just by playing? Show `replay`, then step through its first two tries.
3. At the first red cell, could an hour of experience have helped instead?
4. Step to the end of `replay`. Which hours could have been left out?
5. Which stat can only go down during the contest? Which can only go up?
6. Look at energy alone. What must the start be to win the first two fights? And all of them? Show `energy`, then step through it.
7. Why is the total cost itself one too few?
8. Now experience alone. When you reach an opponent, where does your experience come from?
9. So what does that one opponent ask of your start? Show `experience`, then step through it.
10. Each opponent asks for a different start. Which one do you keep?
11. What if you already have more than you need in one stat?

## Traps

- **Training energy to exactly the total cost.** Ask: "How much energy do you bring to the last fight, and how much does that opponent have?" Let them run `one-step-energy-short`.
- **Forgetting what earlier wins give.** They train past the strongest opponent's experience. Ask what they have on reaching that opponent. Let them run `weak-start-three`.
- **Letting a gap go negative.** Spare energy can't pay for missing experience. Let them run `example-2` without the floor at 0.
- **Checking only the last opponent's experience.** The hardest one may come earlier. Let them run `example-4`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping a sum and a largest value while walking a list.
