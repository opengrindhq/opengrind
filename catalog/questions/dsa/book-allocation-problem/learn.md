## Pattern

Search over the answer. Guess the largest total a student may read, check the guess with one pass, and narrow the guesses.

## Key insight

Because each student gets a run of neighbouring books, a page limit can be checked greedily: keep adding books to the current student until the next book would go over the limit, then start a new student. A limit that needs at most the given number of students works, and so does every bigger limit. That pattern of yes and no answers lets you search for the smallest yes.

## Questions that lead there

1. What is the least the answer can be? What is the most?
2. For one page limit, how do you hand out the books in order so no student goes over?
3. If a limit needs more students than you have, what does a bigger limit do to that count?
4. Why can the greedy hand-out be trusted, given the books must stay in order?
5. How many guesses does the search need, for a total of up to a billion pages?

## Traps

- **Splitting the total evenly.** Ask: "If one book is huge, can the books still be split evenly?" Let them run `uneven-trap`.
- **Off by one on the student count.** Ask: "If exactly as many students as needed are available, is that enough?" Let them run `exact-split-trap`.
- **Forgetting the impossible case.** Ask: "What should happen when there are more students than books?" Let them run `more-students`.

## Prerequisites

- Walking a list with a running total.
- Searching a range of numbers for the smallest value that passes a yes or no check.
