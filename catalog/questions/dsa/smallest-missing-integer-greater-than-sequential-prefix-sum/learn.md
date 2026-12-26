## Pattern

Add up a fixed part of the input, then count up from that sum to the first number the input lacks.

## Key insight

Only the stretch at the front sets where the count starts. From there, a number is passed only when it is in the list, so the first one not in the list is the smallest. A set tells you in one lookup whether a number is there. Each step up passes a different value of the set, so the count is short.

## Questions that lead there

1. Show `question`. Which numbers belong to the stretch, and what do they add up to?
2. How do you know where the stretch ends? Show `stretch`, then step through it. Why does the 12 end it?
3. The numbers after the 12 go up by one too. Why don't they count?
4. What if we kept the longest run anywhere? Show `longest-run`, then step through it. At which step does it go wrong?
5. You have the sum. Why can't the answer be smaller than it? Could it be the sum itself?
6. If the sum is in the list, which number do you try next?
7. With no cleverness at all, how would you find out whether a number is in the list? What does each try cost?
8. That search never uses where the number sits. What could you keep, so that one lookup answers it?
9. Show `count-up`, then step through it. Why is the number it stops at the smallest one missing?
10. How many steps up can there be, for a list of `n` numbers?

## Traps

- **Using the longest run anywhere.** Ask: "Where must the stretch start?" Let them run `later-longer-run`.
- **Going up only once.** Ask: "You went up by one. Could that number be in the list too?" Let them run `skip-present-run`.
- **Stretch of one number.** Ask: "If the list has only one number, what is the sum, and is it in the list?" Let them run `one-number`.

## Prerequisites

- Reading a list from left to right and comparing each number with the one before it.
- Sets: adding a value, and asking whether a value is in one.
