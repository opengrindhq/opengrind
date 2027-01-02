## Pattern

Put every element in a set and compare sizes: the set keeps one of each value.

## Key insight

One copy of each value can stay, and every other copy has to go. A set ends up holding exactly one of each, so the answer is the length of the list minus the size of the set.

## Questions that lead there

1. Show `question`. Which elements could you remove here, and how many have to go?
2. If a value appears four times, how many of its copies can stay? How many must go?
3. Does it matter which copy stays?
4. Say you keep the first copy. How would you tell, for one element, whether it is a first copy or an extra one?
5. Show `look-back`, then step through it. Which elements need the most checks, and why?
6. How many checks is that when all 5,000 values differ?
7. Do you need to know where the earlier copy is, or only whether there was one? What could remember that for you?
8. Show `one-of-each`, then step through it. What happens to the set when a value comes round again?
9. At the end, what does the size of the set tell you? How do you get the removals from it?

## Traps

- **One removal per repeated value.** Ask: "After you remove one 7 from three, how many sevens are left?" Let them run `triple-trap`.
- **Returning the size of the set.** Ask: "Is that how many stay, or how many go?" Let them run `example-1`.
- **Comparing only neighbours.** Ask: "Do equal values have to sit side by side?" Let them run `example-4`.
- **Removing every copy of a repeated value.** Ask: "Could one of them have stayed?" Let them run `all-equal-eight`.

## Prerequisites

- Lists, a single pass over them, and the cost of a loop inside a loop.
- Sets: adding a value, and what happens when it is already there.
