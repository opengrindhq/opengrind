## Pattern

Counting with a recurrence: sort every case by what happens to the last item, and reuse the counts for fewer items.

## Key insight

The last item is in exactly one cycle, of length 1, 2 or 3. Take that cycle away, and the items left over are the same question with fewer items.

## Questions that lead there

1. Show `question`. How do you read off the cycles? Why does the second permutation not count?
2. How would you count with no cleverness at all? How many permutations is that for 15 items?
3. Pick the last item. How many cycles is it in? What lengths can that cycle have?
4. Show `last-cycle` at its first stage. If item 6 stays in place, how many items are left, and what must they do?
5. In how many ways can item 6 be in a cycle of two? Show the next stage.
6. Now a cycle of three. Item 6 moves somewhere. How many items can that one move to? Show the next stage, and compare 6→1→2 with 6→2→1.
7. So how do you get the count for 6 items from smaller counts? Show the last stage.
8. What is the count for no items at all, and why?
9. Work up from there. Show `build-up`, then step through it. Ask for each sum before the step.
10. Which older counts does each step read? How much would you really need to keep?
11. If they gave the cycle of three only n − 1 choices, show `one-choice-short` and step through it. Why does it look right up to 3 items?

## Traps

- **Forgetting the second choice in a cycle of three.** Ask: "Item 4 moves to item 1. Where can item 1 move next?" Let them run `four-scholars`.
- **Counting each set of three items once.** Ask how many different ways round there are for the same three items. Let them run `example-2`: this gives 5, not 6.
- **Saying no items have zero ways.** Then every count is zero. Let them run `example-1`.
- **No remainder.** Small tests pass, because the count first passes the modulus at 15 items. Let them run `fifteen-scholars`.
- **A product past 64 bits, in C++ or Java.** Ask how large (n − 1) × (n − 2) times a count can get. Let them run `big-top`.

## Prerequisites

- What a permutation is, and following it from item to item.
- Multiplying independent choices, and adding separate cases.
- Taking the remainder after each step.
