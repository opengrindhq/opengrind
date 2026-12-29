## Pattern

Binary search on the answer: try a value, check whether it works, and rule out every value on one side of it.

## Key insight

If one power hits every enemy, any bigger power does too, from the same spots. So the powers split once, into those too small and those that work, and one try in the middle settles a whole side. To check one power, stand each bomb as far right as it can go and still hit the leftmost enemy still standing.

## Questions that lead there

1. Show `question`. Place two bombs yourself. What is the smallest power you can manage?
2. Suppose I name a power, such as 1. How would you count the bombs it needs?
3. Look at the leftmost enemy. Which spots can the bomb that hits it stand on?
4. Which of those spots is best for everyone else, and why?
5. With no cleverness at all, how would you find the smallest power that works? Show `each-power`, then step through it.
6. How many powers could that try when the enemies are spread over a billion points?
7. Power 4 works. Which other powers do you now know about? What if power 1 is too small?
8. What is the smallest power worth trying, and which power always works?
9. Which power should you try first? Show `halve-powers`, then step through it.
10. When `mid` works, why does `hi` move onto `mid` and not past it?
11. What changes if every bomb must stand on the leftmost enemy? Show `on-the-enemy`, then step through it.

## Traps

- **Standing the bomb on the leftmost enemy.** Ask: "Who does the left half of that blast hit?" Let them run `enemy-center-trap`, where it gives 3 and not 2.
- **Walking the enemies in the order given.** Ask: "What if the first enemy in the list is the furthest right?" Let them run `falling-row`, where it gives 0 and not 2.
- **Cutting the line at its widest gaps.** Ask: "Which gaps would you cut when they are nearly all as wide?" Let them run `example-1`, where it gives 4 and not 3.
- **Accepting only exactly k bombs.** Ask: "Is it a problem if one bomb is left over?" Let them run `example-2`, where it gives 8 and not 0.
- **Missing an enemy at the very edge of a blast.** Ask: "Is an enemy exactly the power away from the bomb hit?" Let them run `example-3`, where leaving it out gives 11 and not 10.
- **Moving the upper end past a power that works.** Ask: "Could the power you just tried be the answer?" Let them run `example-3`, where it gives 9 and not 10.

## Prerequisites

- Sorting a list.
- Binary search on a sorted list.
