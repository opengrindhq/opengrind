## Pattern

A hash set for instant "is this value here?" checks, and a short walk from every value.

## Key insight

Once a streak's smallest value is chosen, every later value is forced: it is the square of the one before. So only which values are present matters, not where they sit. And squares grow so fast that no walk holds more than five values, so walking from every start stays linear.

## Questions that lead there

1. Show `question`. Which values make the longest streak here? Did their positions matter?
2. How would you find the answer with no cleverness at all? Show `every-group`, then step through it.
3. How many groups does a list of 30 values have?
4. Say a streak starts at 6. How much choice is there about what comes next?
5. So what would you look for, from each start? Show `scan-list`, then step through it.
6. What did the scan do in the steps where the whole list is red?
7. Does the scan ever use a position? Which store answers "is this value here?" in one lookup?
8. Show `square-links`, then step through it. Why does the walk from 1296 need no lookup?
9. Some values are walked through more than once. Could that make it slow again?
10. Start at 2, the smallest value allowed, and keep squaring. When do you pass 100,000? Show `longest-walk`, then step through it.
11. What do you return when no walk reaches two values?

## Traps

- **Requiring neighbours.** Ask: "Must a streak's values sit next to each other in the list?" Let them run `adjacent-trap`.
- **Starting only at the smallest value.** Ask: "Does the longest streak have to hold the smallest number?" Let them run `smallest-start-trap`.
- **Counting squarings.** Ask: "How many values are in the streak 2, 4? How many squarings?" Let them run `steps-trap`.
- **Returning 1 when there is no streak.** Ask: "Is one value alone a streak?" Let them run `no-square`.

## Prerequisites

- Sets: adding a value, and asking whether a value is in it.
- How large an integer a variable can hold, and what a square does to it.
