## Pattern

Simulate the process one step at a time, then find the amount every mark uses up, and divide instead of looping.

## Key insight

Set one litre aside. Each mark burns it with 4 litres from the rest, and the refill takes its place. So the main tank can reach `(main_tank - 1) // 4` marks while refills keep coming. The reserve may run out sooner, so take the smaller of the two.

## Questions that lead there

1. Show `question`. How far does each litre take the truck, and when does fuel move?
2. Show `burn-litres` at its start, with 9 litres and a reserve of 1. What happens at the fifth litre? Then step through it.
3. Why does nothing move at the tenth litre?
4. What if the fifth litre is the last one in the main tank, and the reserve still has some?
5. Show `empty-reserve`. What does this code forget, and which litres did it make up?
6. Between one mark and the next, 5 litres are burned. How much does the main tank really go down when a refill comes?
7. Show `one-aside` at its start, with 12 litres and a reserve of 2. Set one litre aside: how many are in the rest? Step to check.
8. What takes the place of the litre set aside, and how many of the rest does each mark use up?
9. So how many marks can the rest reach? Step to the end.
10. What changes if the reserve holds fewer litres than that?

## Traps

- **Refilling after the reserve is empty.** Ask: "What does the reserve hold after the first mark?" Let them run `reserve-runs-out`.
- **Skipping a refill at an empty tank.** Ask: "The fifth litre empties the main tank. Is a refill due?" Let them run `empty-at-mark`.
- **Forgetting the one set aside.** Ask: "With 4 litres, does the truck ever reach a mark?" Let them run `example-2`.
- **Dividing by 5.** Ask: "Does the main tank really go down by 5 when a refill comes?" Let them run `reserve-exact`.

## Prerequisites

- Division with a remainder.
- Following a loop where a few numbers change together.
