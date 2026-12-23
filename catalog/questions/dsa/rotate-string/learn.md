## Pattern

Join a string to itself, and every rotation of it stands inside the result as a substring.

## Key insight

Shift k moves the first k letters behind the rest. In `s + s`, the second copy already puts those letters there. So shift k is the n letters of `s + s` from position k, and one search for `goal` covers every shift. This needs `goal` to have exactly n letters.

## Questions that lead there

1. Show `question`. What does one shift do to s? Do two by hand.
2. How many shifts until s is back where it began? So how many are worth trying?
3. How would you build shift k from two pieces of s? Show `every-shift`, then step through it.
4. What does that cost for a string of n letters, and which part of the work is thrown away?
5. The moved letters go after the end of s. What could you write after s so that they are already there?
6. Show `shifts-inside` and take two steps. Where do the orange letters stand in the top row?
7. So where does shift k begin, and how long is it?
8. How do you check every shift at once now? Show `goal-inside`, then step through it.
9. What does a failed search tell you? Show `no-match`.
10. Is every match in the joined row a shift? Try s as abc and goal as abcab, then show `length-check`.

## Traps

- **Skipping the length check.** Ask: "Can goal be longer than s and still be a shift?" Let them run `longer-goal-trap`, then `shorter-goal`.
- **Missing the last shift.** Ask: "Which shift leaves the last letter of s at the front?" Let them run `last-shift`.
- **Comparing sorted letters or counts.** Ask whether the same letters in another order are always a shift. Let them run `example-2`.

## Prerequisites

- Cutting a string into pieces and joining strings.
- Substring search: finding one string inside another.
