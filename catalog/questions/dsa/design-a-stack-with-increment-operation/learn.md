## Pattern

A lazy update on a stack: write a change to a whole block once, and settle it only when an item is popped.

## Key insight

An increment covers an unbroken block that starts at the bottom, so its highest item is enough to describe it. Store the amount there, once. It is owed to that item and to every item below. When the item is popped, its amount moves down one place, so the items below are still owed the same.

## Questions that lead there

1. Show `question`. The increment comes before the pops. Which pop should feel it, and which should not?
2. What is the plainest way to do an increment? Show `change-all`, then step to the first increment. How many items changed, and why not five?
3. Step on to the third increment, then to the first pop. How many items did the increment change, and how many did the pop read?
4. So by when does an item really need its amount?
5. Which items can an increment cover? If you may write only one number, beside which item would you put it?
6. Show `owed`, then step to the first increment. What does the 1 in `extra` say about the 7, and about the 4?
7. Step to the next push. Why does the new item start with 0?
8. Step through the next two increments. Why does no item change?
9. Before you step to the first pop: what must it return, and who else is still owed that 10?
10. Step through the pops. Where do the 10 and the 1 meet, and why may they be added together?
11. What if the pop forgot the items below? Show `thrown-away`, then step through its pops. Why is the first one still right?
12. What does each call cost now, and how much space do the two stacks take?

## Traps

- **Raising the top items.** The bottom is the end that was pushed first. Ask: "Which items were pushed first?" Let them run `bottom-not-top`.
- **Throwing the entry away on a pop.** The items below never get their amount. Ask: "Who else was owed this?" Let them run `pop-carries`.
- **Writing past the top.** With fewer than k items, the entry to write is the top one. Let them run `increment-more-than-size`.
- **An increment on an empty stack.** There is no entry to write to, so nothing happens. Let them run `increment-on-empty`.
- **A push onto a full stack.** It must change neither stack. Let them run `full-ignored-pushes`.

## Prerequisites

- A stack: the last item pushed is the first one popped.
- Writing a class with several methods that share its fields.
- What O(1) per call means.
