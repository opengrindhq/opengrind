## Pattern

One pass over the list, asking a set whether each value was already passed.

## Key insight

A repeat is a value you have seen before. Keep every value you pass in a set, which answers "is this one here?" in one lookup on average, and one walk settles every pair.

## Questions that lead there

1. Show `question`. How would you find a repeat with no cleverness at all?
2. Show `every-pair`, then step through it. How many pairs does one check settle?
3. How many pairs is that for 100,000 values?
4. If the list were sorted, where would two equal values sit?
5. Show `sorted-neighbours`, then step through it. When two neighbours differ, why can no earlier value equal the later one?
6. Sorting costs more than one walk. Without sorting, what would you need to know about the values before the current one?
7. Which store lets you ask "did this value come earlier?" without looking at every earlier value?
8. Show `seen-set`, then step through it. When a lookup finds nothing, which pairs does it rule out?
9. Should you add the current value before or after you ask the set? What happens to a list with one value?

## Traps

- **Adding before asking.** Ask: "What does the set say about a value that was just added?" Let them run `single`.
- **Stopping one pair early.** Ask: "Which pair does your loop compare last, and is it the last pair of the sorted list?" Let them run `duplicate-at-end`.
- **Dropping the sign.** Ask: "Are 5 and -5 the same value?" Let them run `opposite-signs`.

## Prerequisites

- Lists, a single pass over them, and the cost of a loop inside a loop.
- Sets: adding a value, and asking whether a value is in it.
