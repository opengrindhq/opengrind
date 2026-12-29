## Pattern

Binary search on the answer: guess a count of operations, check whether it is enough, and rule out every count on one side of it.

## Key insight

Split one operation into two parts. Every number loses y, and the chosen one loses x − y more. So k operations take k × y off everything and give k picks, and a count works when the picks needed are at most k. If k works, k + 1 works too.

## Questions that lead there

1. Show `question`. One operation touches every number. What does it take off the chosen one, and off the others?
2. What is the same for every number, whichever one we choose? Show `one-operation`, one stage at a time.
3. Suppose we do 2 operations. How much has every number lost before we ask which ones were chosen?
4. The 7 has 5 left, and a pick takes 3 more. How many picks does it need? Why do we round up?
5. How do you tell whether 2 operations are enough for all three numbers?
6. With no cleverness at all, how would you find the smallest count that works? Show `try-counts`, then step through it.
7. How many counts could that try when every number is 10,000 and y is 1?
8. Allow one more operation. Can any number need more picks than before? Do we have more picks to spend?
9. So what do the counts look like, in order? Show `two-sides`, one stage at a time.
10. You check one count and it works. Which counts are settled? What if it fails?
11. Which count is surely large enough? Why is the sum of the numbers safe?
12. Which count should you check first? Show `halve-counts`, then step through it.
13. When mid works, why does hi move onto mid and not below it?

## Traps

- **Rounding the picks down.** Ask: "After the picks you counted, is the number at zero yet?" Let them run `floor-trap`.
- **Dividing by x.** The y was already taken off every number. Ask what a pick takes on top of it. Let them run `repeats`.
- **Adding up what is left first, then dividing.** One pick can't be shared between two numbers. Ask who gets the spare part of a pick. Let them run `falling`.
- **Setting hi from the largest number alone.** Clearing one number uses picks the others also need. Let them run `all-equal`, with hi as the largest number divided by x − y.
- **Moving hi below a mid that works.** Ask what happens if mid was the answer. Let them run `example-1`.
- **A 32-bit product in C++ or Java.** At a large mid, mid × y overflows. Let them run `rising-steps`.

## Prerequisites

- Integer division, and rounding up.
- Binary search on a sorted list.
