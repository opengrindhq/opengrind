## Pattern

A greedy choice from the largest digit down, guided by rows worked out in advance that say what the later digits can still do.

## Key insight

Only the remainder matters, and there are at most nine of them. So for each group of inner digits we can store which remainders they can add. A digit is safe when the digits after it can add what is missing.

## Questions that lead there

1. Show `question`. How many of the five digits do you really choose?
2. With no cleverness at all, how would you find the largest one? Show `countdown`, then step through it.
3. Why did the whole first row fail? Could we have known that sooner?
4. If you raise the outer digit by 1, how much does the number grow? What does that do to the remainder? Show `weights`, then step through it.
5. Why is the middle digit different?
6. Say we put 9 on the outside. What must the inner digits be able to do?
7. With no digits left to choose, what can be added? And with only the middle one left? Show `inside-out`, then step through it.
8. Two rows have only even remainders. Why?
9. Now try 9 for the first letter. What is missing, and where do you look it up? Show `fill`, then step through it.
10. Why is it safe to take the first digit that gets a yes?
11. Can you ever run out of digits to try?

## Traps

- **Repairing only the innermost digit.** Fill in 9s, then change only the middle to fix the remainder. Ask what the inner pair adds when k is 5. Let them run `fix-only-innermost-trap`.
- **Counting the middle digit twice.** It has no mirror, so its place value counts once. Let them run `example-2`, which then returns 898.
- **Looking in the wrong row.** After choosing a letter, look at the letters after it, not the row that includes it. Let them run `example-4`.
- **Building the whole number to take its remainder.** A 64-bit integer holds only about 19 digits. Ask what happens at 100,000. Keep every power of ten reduced modulo k.

## Prerequisites

- Remainders, and that a sum's remainder depends only on the remainders of its parts.
- Place value: a digit times a power of ten.
- Filling a list from the back.
