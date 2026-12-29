## Pattern

Greedy matching of two sorted lists, after a split that turns one hard question into two easy ones.

## Key insight

Two penguins with the same wish can never pair, since each would have to be taller (or shorter) than the other. So every pair joins one who wants taller with one who wants shorter, and that makes two line-ups that share nobody. Inside one, take those who want shorter from the shortest up, and compare each with the shortest one waiting. If that one is too tall, so is everyone else waiting.

## Questions that lead there

1. Show `question`. What does the entry -5 tell you about that male? What does the entry 4 tell you about that female?
2. A male and a female both want someone taller. Pick any two heights. Can they pair?
3. So what must be true of the two wishes in every pair? Show `split`, then step through the males.
4. Now step through the females. Can a pair in the first line-up take a partner away from the second?
5. In the first line-up, what single test says whether two penguins can pair?
6. The male of height 3 could dance with the female of height 6 or the one of height 9. Which would you give him, and why?
7. Now sort each side. If the shortest male waiting is too tall for a female, can any other male waiting suit her?
8. If he does suit her, why is it safe to pair them? Show `walk`, then step through it.
9. In the walk, two penguins of height 4 meet. Why don't they pair?
10. How many pairs did the walk compare, out of the 25 we started with?

## Traps

- **Ignoring the sign and matching by height.** Ask: "Do these two want different things?" Let them run `mixed-kinds`.
- **Letting equal heights pair.** Ask whether someone of height 4 is taller than someone of height 4. Let them run `equal-heights-trap`.
- **Moving both positions after a refusal.** Ask: "Who is finished here, and who could still dance?" Let them run `rising-taller`.
- **Swapping the sides in the second line-up.** Ask who has to be the shorter one when it is the females who want taller. Let them run `falling-shorter`.
- **Walking the groups without sorting them.** Ask what the shortest one waiting tells you if the others may be shorter. Let them run `example-4`.
- **Reading past the last one waiting.** Ask what is left to compare once everyone who wants taller has a partner. Let them run `value-edges`.

## Prerequisites

- Sorting a list of numbers.
- Walking two positions through sorted lists in a single pass.
- Saying why a greedy choice is safe, at least informally.
