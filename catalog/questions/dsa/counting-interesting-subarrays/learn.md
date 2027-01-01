## Pattern

A running count from the front of the list, kept as a remainder, and a hash map that counts how many times each remainder has come up.

## Key insight

A part's marks are the count at its end minus the count just before it. The test only looks at a remainder, so the count only needs its remainder too. One lookup then finds every start that works for this end.

## Questions that lead there

1. Show `question`. Which positions are marked? How many marks does the whole list hold, and does it pass?
2. How would you count the parts with no cleverness? Show `every-part`, then step through it.
3. How many parts is that for 100,000 numbers?
4. Keep one count of marks from the front of 4, 1, 7, 3. What is it after each number?
5. The count at the end is 3, and before the 7 it was 1. How many marks does the part 7, 3 hold?
6. So which earlier count would give a part exactly one mark? Show `exact`, then step through it.
7. Why are the red parts missed? Which other earlier counts should have matched?
8. What could you store so that counts 0 and 2 land in one place?
9. Show `remainders`, then step through it. What do you do when the count minus `k` is below zero?
10. Why does the table start with count 0 seen once?
11. Which comes first at each number: looking up, or recording the count? What breaks when `k` is 0?

## Traps

- **Asking for exactly k marks.** Ask: "Does a part with three marks pass when modulo is 2 and k is 1?" Let them run `repeat-mark-trap`, then show the exact-counts picture and step through it.
- **A negative remainder.** In C++, Java and JavaScript, a count of 0 minus a k of 1 stays negative. Let them run `example-1`.
- **Recording the count before the lookup.** With k as 0, each number then finds its own count. Let them run `example-2`.
- **Leaving out the empty start.** Ask what the only part in `one-value-marked` needs to find in the table.
- **Remembering only whether a count was seen.** Ask how many parts end at the last number of `modulo-one`, then let them run it.

## Prerequisites

- Arrays and a single pass over them.
- The remainder operator, and what it gives for a negative number in your language.
- A hash map from a key to a count.
