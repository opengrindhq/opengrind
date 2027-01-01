## Pattern

Separate the items into groups that don't affect each other, sort each group, then merge them by taking turns.

## Key insight

A lowercase letter only has to be in order with other lowercase letters, and an uppercase one with other uppercase letters. So sort each case once on its own. After that, the next letter of either case is always at the front of what is left.

## Questions that lead there

1. Show `question`. What two rules does the answer follow?
2. Look at place 0. Which case does it want, and which letter of that case?
3. What about place 1? And what if that case has no letters left?
4. How would you fill every place that way? Show `pick`, then step through it.
5. How many letters does each step look at? What does that come to for 100,000 letters?
6. Which letters does a lowercase letter have to be in order with? Does an uppercase one ever matter to it?
7. So how could you do all the searching once, before filling any place? Show `split`, then step through it.
8. With both rows in order, where is the next letter of each case? Show `merge` and step through the places where both rows have a letter.
9. The uppercase row has ended and the lowercase one hasn't. What goes into the answer now? Step to the end of `merge`.
10. What if the string has letters of only one case?

## Traps

- **Stopping when the shorter list ends.** Ask: "How many letters went in, and how many came out?" Let them run `leftover-trap`, which has an extra lowercase letter.
- **Adding the leftovers of the lowercase list only.** Ask which list can be the longer one. Let them run `example-2`, where the extra letter is uppercase.
- **Starting with an uppercase letter.** Ask which case the first place wants. Let them run `two-mixed`.
- **Sorting the whole string at once.** Uppercase letters have smaller character codes, so they all come first. Let them run `alternating-sorted`.

## Prerequisites

- Looping over a string and building a list.
- Sorting a list with the language's own sort.
- Telling lowercase from uppercase by comparing characters.
