## Pattern

Binary search on the answer: guess a page limit, check it with one greedy pass, and rule out every limit on one side of it.

## Key insight

If a page limit works, every bigger limit works too, because the same runs still fit. So the limits divide once, into too small and big enough, and one check in the middle settles a whole side.

## Questions that lead there

1. Show `question`. Split the row anywhere you like. What is the largest total in your split?
2. How many ways are there to split these four books between two students? What happens with 30 books and 10 students?
3. Turn it round. Suppose nobody may read more than 11 pages. How would you give out books of 10, 1 and 1 to use as few students as you can?
4. Show `hand-out`, then step through it. When does a new student start?
5. Why does stopping early, when the next book still fits, never help?
6. What is the smallest limit worth trying? Which limit surely works?
7. For books of 10, 20, 30 and 40 and two students, a limit of 70 works. What do you know about 71, without checking it?
8. A limit of 55 needs three students. What does that say about 54?
9. So which limit would you check first? Show `halve-limits`, then step through it.
10. When `mid` works, why does `hi` move onto `mid` and not below it?
11. Now show the picture `strict`, then step through it. Which limit did it throw out by mistake?
12. A check uses fewer students than we have. Does the limit still work, when every student needs a book?

## Traps

- **Accepting a limit only when it needs fewer students.** Ask: "The books need exactly two students, and we have two. Does the limit work?" Let them run `exact-split-trap`, where the strict check ends on 100 and the answer is 60.
- **Asking the check for exactly the given number.** Ask what to do when a limit needs fewer. Let them run `example-2`, where a limit of 10 needs only 2 of the 3 students.
- **Sharing the total evenly.** Ask: "Can one book be bigger than the even share?" Let them run `uneven-trap`.
- **Starting the search below the biggest book.** Ask what the check does with a book that is over the limit on its own. Let them run `one-each`, where the answer 8 is the biggest book.
- **Forgetting the impossible case.** Ask: "What if there are more students than books?" Let them run `more-students`.

## Prerequisites

- A running sum over an array.
- Binary search on a sorted list.
