## Pattern

Greedy choice by place: the first place where two numbers differ decides which is larger, so make the best change at the earliest place that can improve.

## Key insight

For the largest result, raise the first digit below 9 to 9. For the smallest, drop the first digit to 0. Every other change loses at that place or before it.

## Questions that lead there

1. Show `question`. When one digit changes, what else has to change with it?
2. How would you find both results with no cleverness at all? Show `every-change`, then step through it.
3. Look down any column. Where is its smallest result, and where is its largest? Why?
4. So which digits are worth changing to? What is left to choose?
5. Put 9909 beside 9199. Which place tells you the larger one? Do the places after it matter?
6. For the smallest result, which digit would you change, and to what?
7. For the largest, the first digit of 9109 can't go higher. Where do you look next?
8. Show `two-changes`, then step through it. At each step, ask why the crossed-out changes can't win.
9. What is the largest result when every digit is a 9?

## Traps

- **Using the first digit for the largest result too.** Ask: "What if it is a 9 already?" Let them run `leading-nine-trap`.
- **Using one digit for both results.** The two changes are separate. Let them run `example-3`.
- **Changing only the first copy.** Every copy changes together. Let them run `all-equal`.
- **Dropping the biggest digit for the smallest result.** Ask which place counts most. Let them run `example-1`.
- **Assuming some digit is below 9.** Let them run `all-nines`, where the search finds none.

## Prerequisites

- Reading a number as its digits, from the left.
- What a place is worth: thousands, hundreds, tens, ones.
