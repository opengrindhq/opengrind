## Pattern

A set of yes-or-no flags packed into one integer, with a scan from the lowest bit for the first 0.

## Key insight

A row needs one fact, in use or free, and one bit holds that. So 32 rows fit in one 32-bit integer. The scan goes from row 0 up and stops at the first 0, so every row below it is in use.

## Questions that lead there

1. Show `question`. What does each call return, and why does the last one get row 0?
2. What must the pool remember about a row between two calls? What is the least space that takes?
3. There are 32 rows and an integer has 32 bits. How would you use that?
4. An integer has no index to read bit 5 with. How do you bring that bit to a place where you can read it?
5. Show `looks`, then step through it. Why does the last `my_malloc` stop at row 1, with row 3 free too?
6. In the same picture, how many rows does `my_free` look at? Why is that enough?
7. Now a row must change and the other 31 must not. Which number would you OR in to set bit 2? Which would you AND with to clear it?
8. Show `writes`, then step through it. What is different about the mask of a release? Why does the second release have none?
9. After 31 allocations, which row is left? Show the first stage of `last-row`. What does a loop that stops at row 30 say? Then show the second stage.
10. What does each call cost? Does it grow with the number of calls?

## Traps

- **Stopping one row early.** Ask: "What is the number of the last row, and does your loop reach it?" Let them run `fill-row`: the last allocation gives -1 where 31 is right.
- **Flipping the bit without looking first.** Ask: "Row 1 is released twice. What does its bit say now?" The second flip marks it in use again. Let them run `example-3`: the last call gives 3 where 1 is right.
- **Counting up and forgetting released rows.** Ask: "Row 0 came back. Who gets it next?" Let them run `example-1`: the last call gives 2 where 0 is right.
- **Saying true for every release.** Ask what the caller learns from the answer. Let them run `example-2`: its first release is of a row nobody had.
- **Asking whether the masked value is above zero, in Java or JavaScript.** Row 31 is the sign bit, so the masked value is negative while that row is in use. Let them run `fill-and-overflow`: row 31 is handed out twice, where the last call should give -1.

## Prerequisites

- Binary: which power of two each bit of an integer stands for.
- The operators: shift left and right, AND, OR, and NOT, which swaps every bit.
- Keeping state in a class across several calls.
