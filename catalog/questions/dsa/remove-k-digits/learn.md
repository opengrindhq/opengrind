## Pattern

A monotonic stack: keep the best answer so far while reading once, and let each new item take worse ones off the end.

## Key insight

When a digit goes, the next one moves into its place. So while removals are left, a kept digit that is bigger than the new one should go. The kept digits never go down until the removals run out, so only the last of them needs comparing.

## Questions that lead there

1. Show `question`. Two numbers have the same length. How do you tell which is smaller?
2. Is the largest digit the one to remove? Show `largest-goes`, then step through it.
3. When you remove one digit, what moves into its place? When does that make the number smaller?
4. So which single digit would you remove first? What if the digits never go down? Show `rounds`, then step through it.
5. What does each round read again that it already knew?
6. What is true of the digits kept so far, while removals are left? Which one must a new digit be compared with?
7. Can one new digit take off more than one? Show `one-pass`, then step through it.
8. What do you do with removals left after the last digit? What about zeros in front?
9. What happens when no removal is left and a smaller digit comes? Show `removals-gone`.
10. How many times can one digit be added and taken off in total?

## Traps

- **Removing the largest digit.** Ask: "Is the largest digit always the one that makes the number smallest when it goes?" Let them run `middle-pick`.
- **Taking off only one digit.** Ask: "Can the new digit be smaller than several of the kept ones?" Let them run `multi-pop`.
- **Forgetting removals left at the end.** Ask: "What if no digit is ever bigger than the next?" Let them run `increasing`.
- **Leaving zeros in front.** Ask: "What should the answer look like when the kept digits start with zero?" Let them run `zeros-lead`.
- **Returning an empty string.** Ask: "What if every digit is removed?" Let them run `remove-all-digits`.

## Prerequisites

- Reading a string one character at a time, and comparing digits as characters.
- A list used as a stack: adding and taking off at the end.
