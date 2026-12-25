## Pattern

Count how often each item appears, then give the biggest counts the cheapest places. This is a greedy choice after sorting by frequency.

## Key insight

A letter adds its count times the presses of its place. The places have fixed costs, eight at each number of presses. So the eight biggest counts take one press, the next eight take two, and so on.

## Questions that lead there

1. Show `question`. How many letters can cost one press, across the whole keypad?
2. This word has ten different letters. What must happen to two of them?
3. What if we hand out places as the letters come? Show `first-come`, then step through it.
4. At the last step, which two letters pay two presses each time? What would you trade?
5. If you trade a count of 3 with a count of 1, how much does the total change?
6. Does it matter which key a letter is on, or only its place on that key?
7. So which counts should get the eight one-press places? Now show `biggest-first`, then step through it.
8. Look at the blue and orange counts. Can any trade still lower the total?
9. With the counts in order, numbered from 0, how do you get the presses from that number?

## Traps

- **Handing out places as letters come.** Ask: "Does the letter that comes first deserve the cheapest place?" Let them run `freq-trap`.
- **Seven keys instead of eight.** Ask how many keys can carry letters. Let them run `eight-distinct`.
- **Moving to two presses one letter late.** Ask what the ninth letter costs. Let them run `nine-distinct`.
- **Sorting smallest first.** Ask: "Which should take a one-press place, a letter typed six times or one typed once?" Let them run `heavy-late-letter`.

## Prerequisites

- Counting items with an array or a map.
- Sorting a list of numbers.
- Whole-number division.
