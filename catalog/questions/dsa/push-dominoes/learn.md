## Pattern

One walk along the line, from each push to the next, settling the stretch between them.

## Key insight

Only the two pushes at the ends of a stretch can change it. If they point the same way, the whole stretch falls that way. If they point at each other, each takes half and an odd middle domino stays up. If they point apart, nothing falls.

## Questions that lead there

1. Show `question`. What happens to the domino right after the R, one second later?
2. How would you find the final line with no cleverness at all? Show `seconds`, then step through it.
3. Two dominoes are still standing at the end. Why is each of them still up?
4. How many seconds could a line of 100,000 dominoes take, and how much looking is that?
5. Take the standing dominoes between two pushed ones. Can a push from outside that stretch ever get in?
6. So two letters decide a stretch. Which pairs of letters are possible, and what does each pair do?
7. When the two pushes face each other, who gets the middle domino? Try three dominoes between them, then four.
8. The dominoes at the front have no push before them. What could you add so they need no special case?
9. Show `stretches`, then step through it. Ask what each stretch will do before stepping.
10. Show `even-stretch`, then step through it. What is different when the count is even?
11. Show `ends`, then step through it. What do the added pushes change, and what do they leave alone?
12. Would "take the nearest push" work instead? Show `nearest-push`, then step through it.

## Traps

- **Giving an odd middle to one side.** Ask in which second each push reaches the middle domino. Let them run `one-middle-trap`.
- **Taking the nearest push and picking a side on a tie.** Ask what happens when both are equally near. Let them run `wide-middle-trap`.
- **Changing the line while still looking along it.** In the second-by-second version, a push then runs many places in one second. Let them run `even-meeting`.
- **Forgetting the front of the line.** Without the added `L`, the dominoes before the first push are never filled. Let them run `trail-left`.
- **Filling a stretch whose pushes point apart.** Ask which way each of the two pushes travels. Let them run `left-then-right`.
- **Simulating a long line.** Ask how many seconds the falling could last. Let them run `wide-open-line`.

## Prerequisites

- Walking along a string once and remembering a position.
- Filling part of a list with one value.
- Dividing a whole number by two and rounding down.
