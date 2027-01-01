## Pattern

One scan that carries the best item so far, with a rule for ties.

## Key insight

A press takes its own time less the time of the press before it. A press that loses once can never win, so the best so far is the only press to remember.

## Questions that lead there

1. Show `question`. Button 2 is pressed last, at 13. Does that make it the longest press?
2. Which two numbers tell you how long a press took?
3. The first press has nothing before it. What do you subtract?
4. Show `every-time`, then step through the six presses. What does the length of each stretch stand for?
5. Three presses took the longest time. Which button is the answer, and why?
6. How much does that list hold for a thousand presses? Which of its numbers could still matter halfway through?
7. Once a longer press has come, can the shorter one ever be the answer?
8. So what is the least you need to carry from one press to the next?
9. Show `keep-best`, then step through it. Before each step, ask whether the box will change.
10. At the fourth press the times are equal. What decides now? And at the fifth?

## Traps

- **Starting the clock at the first press.** That press is then never measured. Ask how long the very first press takes. Let them run `first-press-long`.
- **Keeping the first of a tie.** Ask what happens when a new press takes exactly as long as the best. Let them run `example-2`.
- **Letting the last of a tie win.** Comparing with "at least as long" replaces the best on every tie. Let them run `example-4`.
- **Comparing the index before the time.** A shorter press with a smaller index must not win. Let them run `example-1`.
- **Adding up one button's presses.** Ask whether the question is about a button's total or a single press. Let them run `example-4`.

## Prerequisites

- Arrays and a single pass over them.
- Keeping the largest value seen so far in a variable.
