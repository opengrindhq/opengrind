## Pattern

Work out what can be done first, then what that unlocks, one step at a time, like a list of tasks with prerequisites.

## Key insight

A recipe can be made exactly when its last missing item arrives. So count what each recipe still lacks, and let each item that arrives lower those counts. A recipe is made when its count hits zero, and that can happen in any order the items arrive.

## Questions that lead there

1. Which recipes can you make right now, with only the pantry? Make them in your head.
2. Does making one of them help any other recipe? Which one?
3. If a recipe is listed before the dish it needs, what does a single pass do with it?
4. For a recipe needing three items, how do you know when it is ready?
5. When an item is ready, which recipes does it touch? How do you find them quickly?
6. What do you do with a recipe whose count drops to zero, and why?

## Traps

- **Reading the list once.** Ask: "What if a recipe is listed before the dish it needs?" Let them run `chain-listed-backwards`.
- **Treating dishes as plain items.** Ask whether a made dish can help another recipe. Let them run `roll-then-wrap`.
- **Recipes that need each other.** Ask what happens when neither can start. Let them run `mutual-need`.

## Prerequisites

- Maps and lists of names.
- A queue, used as a to-do list.
- Thinking about a list of tasks where some must come first.
