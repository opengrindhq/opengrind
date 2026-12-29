## Pattern

Find the part of the string that is free to change, then step that part to its next arrangement.

## Key insight

A palindrome is fixed by its left half and its middle digit. The middle digit has no partner, so it stays. A greater left half always gives a greater palindrome, so the answer comes from the very next arrangement of the left half.

## Questions that lead there

1. Show `question`. If you change the first digit of a palindrome, what else has to change?
2. Can the middle digit trade places with another one? How many times does each digit appear?
3. So which digits are really free? How would you try every choice? Show `every-half`, then step through it.
4. Take two different left halves. Which of their palindromes is greater, and where is that decided?
5. How many left halves can 10 different digits make? Is it worth listing them?
6. Show `raise-half` and step to the first `i`. If the digits before `i` stay the same, can the half still go up?
7. Step until `i` stops. Why can this digit go up when the others could not?
8. Which digit should replace it? Why look for it from the right end? Step until the swap.
9. The half is greater now, but by too much. What order should the digits after `i` be in? Step to the end.
10. What does it mean if `i` finds no digit to raise?
11. Show `middle-moves`, then step through it. Which digit is copied that should not be?

## Traps

- **Moving the middle digit.** Ask how many times each digit appears before and after. Let them run `middle-digit-trap`.
- **Leaving the digits after the swap as they are.** Ask whether they could be put in a smaller order. Let them run `example-4`.
- **Swapping with the leftmost of two equal digits.** Ask whether the digits after the swap still never rise. Let them run `example-4`.
- **Treating an equal digit as larger.** Ask what swapping two equal digits changes. Let them run `zeros`.
- **Returning the input when nothing greater exists.** The answer is then the empty string. Let them run `descending-halves`.

## Prerequisites

- Palindromes, and mirroring a string.
- Comparing two strings of the same length: the first digit that differs decides.
- Swapping two items and reversing part of a list.
