## Pattern

Factors come in pairs that multiply to n, so testing up to the square root finds them all.

## Key insight

When d divides n, so does n ÷ d. A factor above the square root has its partner below it. The small factors are found in increasing order and their partners in decreasing order, so the partners are read from the back.

## Questions that lead there

1. Show `question`. How would you find the third blue number with no cleverness at all?
2. Show `every-number`, then step through it. Why is the answer the number that brings the count to k?
3. What should come back when the count never reaches k?
4. If 2 divides 16, what other number must divide 16? Show `partners` with the pairs only.
5. As the factor grows, what happens to its partner? Where do they meet? Show the middle.
6. What is left to find past the middle? Now show the same pairs again.
7. Show `close-in`, then step through it. Why can the numbers above n ÷ d be crossed out without a test?
8. The number 4 is its own partner. How many times should it be kept?
9. In what order did the partners arrive? How do we get one list in increasing order? Show `join`, then step through it.
10. Which index of the joined list holds position k?

## Traps

- **Keeping only the small half.** Ask where the partners of the small factors went. Let them run `past-the-root`.
- **Counting from zero.** Ask which index holds the first factor. Let them run `first-factor`.
- **Listing the square root twice.** Ask how many times 4 is a factor of 16. Let them run `square-root-once`.
- **Not reversing the partners.** Ask which partner was found first, and whether it is the smallest. Let them run `past-the-root`.
- **Reading past the end.** Ask what happens when k is larger than the number of factors. Let them run `one-too-many`.

## Prerequisites

- Testing whether one number divides another, with the remainder operator.
- Lists, and reading one from the back.
- What a square root is.
