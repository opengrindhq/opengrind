## Pattern

Keep a running answer while you read a sequence, and let each new item undo the earlier ones that it makes worse.

## Key insight

A bigger digit that sits in front of a smaller digit is the one to remove, because the smaller digit moves forward and the number shrinks most at that place. Keep the digits in order, and when a new digit comes in, pop the bigger digits in front of it while removals are left. The kept digits then never go down, and whatever removals are left come off the end.

## Questions that lead there

1. If you could remove one digit, which one would make the number smallest, and why does the position matter more than the size?
2. When the digits go up and then drop, which digit should go, the bigger one or the smaller one?
3. What do you know about the kept digits once you have popped every bigger digit in front of a new one?
4. What should you do with removals still left when you reach the last digit?
5. How do you turn the kept digits into an answer that has no leading zeros?
6. How many times can a digit be pushed and popped in total?

## Traps

- **Leading zeros.** Ask: "What should the answer look like when the digits left start with zero?" Let them run `zeros-lead` on a plan that does not strip zeros.
- **Popping only one digit.** Ask: "Can one new digit be smaller than several of the digits kept so far?" Let them run `multi-pop` on a plan that pops at most one digit per new digit.
- **Removing the biggest.** Ask: "Is the largest digit always the one that makes the number smallest when it goes?" Let them run `middle-pick` on a plan that drops the k largest digits.

## Prerequisites

- Strings and reading them one character at a time, with comparisons between digits.
- Lists used as stacks, pushing and popping at the end.
