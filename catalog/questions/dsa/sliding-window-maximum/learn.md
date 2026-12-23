## Pattern

A sliding window that needs its largest number, kept with a monotonic deque: only the numbers that can still win wait in it.

## Key insight

Once a later number is at least as big, the earlier one can never win again, because it leaves the window first. Drop it. The numbers still waiting go down in value, so the front is always the answer.

## Questions that lead there

1. Show `question`. What is the largest number in the first window? And in the next?
2. How would you find every answer with no cleverness? Show `every-window`, then step through it. What are the grey cells?
3. How many reads is that for 100,000 numbers and a window of 50,000?
4. Say you remember only the largest number. What goes wrong when it leaves the window?
5. A heap keeps them all. Show `heap`, then step through it. When is its top not the answer?
6. At the last step, which numbers in the heap could still be an answer?
7. The 2 is waiting when a 6 arrives. Is there any window still to come that holds the 2 but not the 6?
8. So what can you do with the 2? And with a 5 that arrives after a 9?
9. If you always drop the beaten ones, what order are the rest in? Show `deque`, then step through it.
10. How many times can one number go in and come out?

## Traps

- **Keeping a largest number that has left the window.** Ask: "The 5 has slid out. Is anything here going to remove it?" Let them run `fading-leader`.
- **Dropping the front one step late.** Ask: "With a window of one, how many numbers can be waiting?" Let them run `unit-width`.
- **Dropping a smaller newcomer.** Ask: "The 5 is smaller than the 9. Which of them leaves first?" Let them run `example-4`.
- **Stuck on equal numbers.** The older one may go, because the newer one stays longer. Keeping both also gives the right answers.

## Prerequisites

- Moving a window over a list with two positions.
- A deque, a list that adds and removes at both ends.
- What a heap gives you: the largest item, and the cost of adding and removing.
