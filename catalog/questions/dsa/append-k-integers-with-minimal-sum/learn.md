## Pattern

Take the cheapest items first, and use sorting to take them a whole gap at a time.

## Key insight

Call a number free when it is not in the list. The smallest sum always comes from the `k` smallest free numbers, because swapping any of them for a larger one raises the sum. In sorted order, the free numbers sit in gaps between listed values. A gap's count is one subtraction, and its sum is one formula. After the largest listed value, every number is free.

## Questions that lead there

1. Show `question`. Which positive number would you append first? Which one next?
2. Could skipping a small free number ever help? What if you swapped it back in?
3. How would you find the free numbers with no cleverness at all? Show `count-up`, then step through it.
4. What does that walk cost when `k` is 100 million?
5. Which numbers got in the way? If you visit only those, in what order should you go?
6. The last listed value you passed is `last`, and the next one is `x`. How many free numbers lie between them?
7. Show `one-sum` up to the green numbers. How do you add consecutive numbers without a loop? Then reveal the rest.
8. What if a gap holds more free numbers than you still need?
9. Show `gap-walk`, then step through it. The list ends after 5 and you still need one number. Where is it?

## Traps

- **Ignoring the list.** Ask: "What if 2 is already in the list?" Let them run `taken-below-k`.
- **Stopping after the last gap.** Ask: "Which numbers are free after the largest listed value?" Let them run `tail-trap`, then show the no-tail picture.
- **Counting a gap between two equal values.** Ask: "What does the subtraction give between 5 and another 5?" Let them run `repeated-values`.
- **A 32-bit total in C++ or Java.** Ask: "About how large is the sum of 100 million numbers?" Let them run `limits-top`.

## Prerequisites

- Sorting a list and dropping repeats.
- Counting the whole numbers between two others.
- A set, for asking whether a number is in the list.
