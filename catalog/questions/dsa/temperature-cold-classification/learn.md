## Pattern

Turn a rule in words into one comparison, then check the edge of the rule.

## Key insight

A reading is either below 15 or it is not, so one comparison settles its label. The reading 15 is not below itself, so it is Not Cold.

## Questions that lead there

1. Show `question`. What are the two labels, and what decides between them?
2. You could write a list with a label for every reading. How many entries would it need?
3. Going up that list from -90, how many times does the label change?
4. Show `every`. Say 14 is Cold. What does that tell us about every lower reading, and why? Then take the first step.
5. Is 22 below 15? What does that answer tell us about 60? Then take the next step.
6. Before the last step, ask: is 15 below 15? Then take it. Which readings are still without a label?
7. What does the code return for 0, and for -15? Do they need a check of their own?
8. Show `signs` and take one step. Which of the three examples would catch the wrong sign, `<=`? Then take the next step.
9. Which reading would you try to tell the two signs apart? Take the last step.

## Traps

- **Counting 15 as cold.** Ask: "Is 15 below 15?" Let them run `boundary-fifteen`.
- **Comparing with 14 instead of 15.** `temperature < 14` leaves out 14. Ask: "Is 14 below 15?" Let them run `example-1`.
- **Spelling a label another way.** Ask: "Does your label match the question letter by letter?" With `Not cold`, let them run `highest-limit`.

## Prerequisites

- The comparison signs `<` and `<=`, and what each says about two equal numbers.
- An if and else that returns one of two strings.
